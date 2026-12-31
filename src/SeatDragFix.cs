using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace SeatDragFix
{
    // Fix: kerbals seated on an external command seat (KerbalSeat) keep producing
    // stock aero drag even when the seat is inside a closed fairing / cargo bay.
    //
    // How it works in KSP 1.12.5 (verified in decompiled Assembly-CSharp):
    //  - A seated kerbal is a Part (partInfo.name "kerbalEVA") coupled as a child
    //    of the seat part (part.parent == seat part, which has a KerbalSeat module).
    //  - Drag is applied by FlightIntegrator.UpdateAerodynamics(Part), which returns
    //    early when part.ShieldedFromAirstream is true.
    //  - ModuleCargoBay (used by cargo bays and procedural fairings) fails to add
    //    the seated kerbal part to its shield list, while the seat part itself IS
    //    correctly shielded.
    //  - Patching the ShieldedFromAirstream property getter alone is unreliable
    //    because Mono JIT inlines that trivial getter into its callers.
    //    So we patch FlightIntegrator.UpdateAerodynamics itself: right before it
    //    runs, temporarily mark the seated kerbal part as shielded when its parent
    //    seat part is shielded, then restore the original value afterwards.
    //    UpdateAerodynamics resets dynamicPressure to 0 before its own shielded
    //    early-return, so ModuleLiftingSurface (also present on kerbalEVA) sees
    //    zero dynamic pressure and applies no lift/drag either.
    //
    // Performance: the per-part per-physics-tick cost is a null check and one
    // StartsWith() on the prefab name; only KerbalEVA parts sitting on a KerbalSeat
    // do any further work. Diagnostic logging allocates only when the state changes.

    [KSPAddon(KSPAddon.Startup.MainMenu, true)]
    public class SeatDragFixAddon : MonoBehaviour
    {
        internal static bool patched;

        private struct LogEntry
        {
            public bool parentShielded;
            public bool applied;
        }

        private static readonly Dictionary<int, LogEntry> lastLogged = new Dictionary<int, LogEntry>();

        private void Awake()
        {
            if (patched)
                return;

            try
            {
                var harmony = new Harmony("local.SeatDragFix");
                harmony.PatchAll(typeof(SeatDragFixAddon).Assembly);
                patched = true;
                Debug.Log("[SeatDragFix] Harmony patches applied (v2)");
            }
            catch (Exception e)
            {
                Debug.LogError("[SeatDragFix] Failed to apply patches: " + e);
            }
        }

        // Hot path: called for every part, every physics tick.
        internal static bool IsSeatedKerbal(Part part)
        {
            if (ReferenceEquals(part, null))
                return false;

            AvailablePart info = part.partInfo;
            if (info == null || info.name == null ||
                !info.name.StartsWith("kerbalEVA", StringComparison.Ordinal))
                return false;

            Part parent = part.parent;
            if (ReferenceEquals(parent, null))
                return false;

            PartModuleList modules = parent.Modules;
            return modules != null && modules.Contains("KerbalSeat");
        }

        // Diagnostic log: only does work (and allocates a string) when the state changes.
        internal static void LogState(Part part, bool parentShielded, bool applied)
        {
            try
            {
                int id = part.GetInstanceID();
                LogEntry prev;
                if (lastLogged.TryGetValue(id, out prev) &&
                    prev.parentShielded == parentShielded && prev.applied == applied)
                    return;

                lastLogged[id] = new LogEntry { parentShielded = parentShielded, applied = applied };
                Debug.Log("[SeatDragFix] kerbalEVA part '" + part.name +
                          "' parent='" + (part.parent != null ? part.parent.name : "<null>") +
                          "' parentShielded=" + parentShielded +
                          " applied=" + applied);
            }
            catch
            {
                // never let diagnostics break the game
            }
        }
    }

    // Patch the actual consumer of ShieldedFromAirstream.
    [HarmonyPatch(typeof(FlightIntegrator), "UpdateAerodynamics")]
    internal static class FlightIntegratorUpdateAerodynamicsPatch
    {
        private static bool Prefix(Part part, out bool __state)
        {
            __state = false;
            try
            {
                if (!SeatDragFixAddon.IsSeatedKerbal(part))
                    return true;

                bool parentShielded = part.parent.ShieldedFromAirstream;
                if (parentShielded && !part.ShieldedFromAirstream)
                {
                    part.ShieldedFromAirstream = true;
                    __state = true;
                }
                SeatDragFixAddon.LogState(part, parentShielded, parentShielded);
            }
            catch (Exception)
            {
                // Never let an exception escape into KSP's physics loop.
            }
            return true;
        }

        private static void Postfix(Part part, bool __state)
        {
            if (!__state || ReferenceEquals(part, null))
                return;
            try
            {
                part.ShieldedFromAirstream = false;
            }
            catch (Exception)
            {
                // ignore
            }
        }
    }
}
