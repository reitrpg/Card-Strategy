# Architecture

## Runtime boundaries
- **Core**: battle state, dice, effects and save models. No UI dependencies.
- **Data**: XML parsing and schema validation. XML is data only and cannot execute code.
- **Client**: Blazor UI, HTML/CSS and browser integration.
- **VFX**: presentation-only requests. VFX never resolves damage, dice, death or turn order.
- **Mods (planned)**: XML content first; custom behavior must use an allow-listed effect API. Never load arbitrary mod assemblies or grant unrestricted filesystem/network access in the browser.

## Current scope
This is a foundation, not a completed LoR recreation. Dice clash resolution is intentionally a small vertical slice; page targeting, light/emotion, passives, status effects, enemy parts, full deck flow, ACT progression and replay remain to be implemented against the confirmed game rules.

## Data and saves
Static definitions use versioned XML. Player progress uses versioned JSON. Browser persistence will use browser storage rather than assuming a local filesystem.
