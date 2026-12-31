# Changelog

## 1.0.0 — 2026-12-30

- Initial release.
- Fixes seated kerbals (external command seats / `KerbalSeat`) still producing stock aero drag when enclosed in a closed procedural fairing, cargo bay or service bay.
- Implementation: Harmony patch on `FlightIntegrator.UpdateAerodynamics(Part)` that temporarily marks a seated `kerbalEVA` part as shielded when its parent seat part is shielded, and restores the state afterwards.
- Requires Harmony 2 (`000_Harmony` / CKAN `Harmony2`).
