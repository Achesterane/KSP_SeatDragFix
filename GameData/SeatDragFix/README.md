# Seat Drag Fix

Fixes the stock KSP bug where a Kerbal sitting in an external command seat (EAS-1, KerbalSeat parts) keeps producing aerodynamic drag even when fully enclosed in a closed procedural fairing, cargo bay or service bay.

## The bug

- Seated kerbals are `kerbalEVA` parts coupled as a child of the seat part (`part.parent` = seat part) and use the stock `KerbalEVADragCube`.
- `FlightIntegrator.UpdateAerodynamics(Part part)` skips a part only when `part.ShieldedFromAirstream` is `true`.
- The cargo-bay / fairing occlusion logic (`ModuleCargoBay`) never assigns a shield to the seated kerbal part, although it does shield the seat part itself. As a result, a kerbal inside a closed fairing still adds its full stock drag (about 10x when lying down), while heating is shielded.

## The fix

A tiny Harmony patch on `FlightIntegrator.UpdateAerodynamics(Part)` (the actual consumer of the shielded flag; the `ShieldedFromAirstream` property getter alone is unreliable because Mono JIT inlines it into callers):

- Before KSP computes aero for a part, if the part is a `kerbalEVA` whose parent part has a `KerbalSeat` module and that parent seat part is currently shielded (`ShieldedFromAirstream == true`), the kerbal part is temporarily marked as shielded.
- `UpdateAerodynamics` then takes its own shielded early-return path (which also resets `dynamicPressure` to 0, so the kerbal's `ModuleLiftingSurface` applies no lift/drag either).
- After the call the original shielded value is restored, so opening the cargo bay / jettisoning the fairing brings drag back automatically and no stale state is left behind.

Empty seats, free EVA kerbals and seats exposed to the airstream are unaffected.

## Requirements

- Kerbal Space Program 1.12.x (developed and tested against 1.12.5)
- [Harmony 2](https://github.com/KSPModdingLibs/HarmonyKSP) (`000_Harmony`, CKAN identifier `Harmony2`)

## Install

Copy the `GameData/SeatDragFix` folder into your KSP `GameData` folder (or install with CKAN when available).

Check `KSP.log` for:

```
[SeatDragFix] Harmony patches applied (v2)
```

When a kerbal sits inside a closed fairing you will also see a state-change line such as:

```
[SeatDragFix] kerbalEVA part 'kerbalEVA (Jebediah Kerman)' parent='...' parentShielded=True applied=True
```

If `parentShielded=False` the seat itself isn't recognised as enclosed by the fairing/bay (the fix then cannot apply), which is useful when diagnosing a specific craft.

## Performance

- The patch runs per part per physics tick inside the existing `FlightIntegrator` loop: one null check and one `StartsWith("kerbalEVA")` on the prefab name for ordinary parts, no allocations, no reflection.
- Only `kerbalEVA` parts seated on a `KerbalSeat` do further work (a module-list check and two bool field writes per tick).
- Diagnostic logging allocates a string only when the shielded state changes.

## Build

Run `build.bat` (adjust `KSP_DIR` / `CSC` at the top if needed). It compiles `src\SeatDragFix.cs` + `src\AssemblyInfo.cs` against the KSP and Harmony assemblies, writes the DLL into `GameData\SeatDragFix\`, and packs a release zip into `dist\`.

## License

MIT — see `LICENSE`.
