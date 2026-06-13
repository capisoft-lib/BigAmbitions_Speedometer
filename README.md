# Speedometer

A lightweight in-car speed HUD for Big Ambitions — **analog dial** or **numeric panel**, with automatic dial scaling to your current vehicle's top speed.

| | |
|---|---|
| **Game** | Big Ambitions EA **0.11 Experimental** |
| **Languages** | All **22** Big Ambitions interface languages |
| **Requires** | [`LIB_BaPlayerLocation`](https://github.com/capisoft-lib/BigAmbitions_LIB_BaPlayerLocation) |
| **Pairs well with** | [`Better Fines`](https://github.com/capisoft-lib/BigAmbitions_BetterFines) — see your speed while traffic enforcement is active |
| **Author** | [capisoft-lib](https://github.com/capisoft-lib) — community mod, not affiliated with Hovgaard Games |
| **Source & updates** | [github.com/capisoft-lib/BigAmbitions_Speedometer](https://github.com/capisoft-lib/BigAmbitions_Speedometer) |

## Features

| Feature | Default |
|---|---|
| Display style | **Analog dial** (switch to numeric panel in options) |
| Analog dial max speed | **Automatic** — matches the current car's top speed |
| Units | **km/h** (optional mph) |
| Show in car | **on** (outdoor map only; hidden indoors and on foot) |
| HUD size | **100%** |
| Position | Bottom-right, offset from screen edges |

### Analog dial

- Procedural chrome dial with needle, digital readout, and scale labels.
- **Dial max speed follows the vehicle** — reads the runtime speed limiter (`SpeedLimiterModuleWrapper`) when present, otherwise `VehicleType.maxSpeed`, with a 100 km/h fallback.
- Switch cars (including modded or tuned vehicles) and the dial rescales immediately.
- Red zone starts at **75%** of dial max.
- Speed display rounds **up** (e.g. 79.2 km/h at the cap shows as **80**).

### Numeric panel

- Compact green-on-dark speed readout with the same unit and visibility rules.

## Options

In-game: **ESC → Options → Mod → Speedometer** (and optional `speedometer_config.json`).

| Key | Default | Description |
|---|---|---|
| `display_style` | `"analog"` | `"analog"` or `"numeric"` |
| `use_mph` | `false` | Show mph instead of km/h |
| `show_in_car` | `true` | Hide HUD when not driving outdoors |
| `hud_scale` | `1.0` | HUD size multiplier (0.5–2.0) |
| `offset_x` | `400` | Pixels from the right screen edge |
| `offset_y` | `36` | Pixels from the bottom screen edge |
| `smoothing` | `8` | Needle/display smoothing (1–30) |

Copy `speedometer_config.json.example` to `ModsLocal/Speedometer/speedometer_config.json` for local tuning.

**Note:** The manual **Max speed** option was removed in **0.11.1** — the analog dial now scales automatically from the current vehicle.

## Repository layout

This repository **is** the mod (flat layout — copy the repo root into `Assets/Mods/Speedometer/`).

```text
Scripts/ Locales/ tools/              Unity mod sources
ModManifest.asset  Speedometer.asmdef
speedometer_config.json.example      runtime config template
REQUIRED_MODS.txt                    dependency hint (LIB_BaPlayerLocation)
releases/                            Steam Workshop copy (changelog, descriptions)
```

## Development

Requires [Big Ambitions Modding SDK](https://github.com/HovgaardGames/BigAmbitionsModding) (Unity **2022.3.62f2**) and [`LIB_BaPlayerLocation`](https://github.com/capisoft-lib/BigAmbitions_LIB_BaPlayerLocation).

```bash
git clone https://github.com/capisoft-lib/BigAmbitions_Speedometer.git
```

1. Copy this repo into your SDK at `Assets/Mods/Speedometer/` (and install `LIB_BaPlayerLocation`).
2. **Mod Builder → Build + Install** for `LIB_BaPlayerLocation`, then `Speedometer`.

Or from a [BigAmbitions_DevEnv](https://github.com/capisoft-lib/BigAmbitions_DevEnv) workspace:

```powershell
bigambitions\scripts\deploy-speedometer.ps1
```

Output: `%LocalLow%\Hovgaard Games\Big Ambitions\ModsLocal\Speedometer\`

Regenerate locale JSON after editing `tools/generate_speedometer_locales.py`:

```powershell
python bigambitions/Assets/Mods/Speedometer/tools/generate_speedometer_locales.py
```

## Licence

[LICENSE](LICENSE)
