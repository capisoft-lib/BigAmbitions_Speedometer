[b]Speedometer[/b]

[b]Speedometer[/b] adds a lightweight in-car speed HUD while you drive on the outdoor map: choose a full [b]analog instrument cluster[/b] (speed, tach, fuel, engine warning, mileage) or a compact [b]numeric panel[/b].

Subscribe on Steam Workshop, then enable [b]Speedometer[/b] and [b]LIB BA Player Location[/b] in the in-game [b]Mods[/b] menu.

[b]Localization:[/b] Options and labels follow your game language — all [b]22[/b] Big Ambitions interface languages supported.

[b]Source code and updates:[/b] [url=https://github.com/capisoft-lib/BigAmbitions_Speedometer]GitHub — capisoft-lib/BigAmbitions_Speedometer[/url]


[b]What's new in 0.11.2[/b]

[list]
[*][b]Analog instrument cluster[/b] — auto-scaled speed dial, tachometer, fuel gauge, engine check-light, and mileage readouts
[*][b]Numeric panel[/b] — compact speed readout; [b]HUD size[/b] and [b]offset[/b] sliders appear only in numeric mode
[*][b]Menu visibility[/b] — analog HUD hidden in menus; numeric mode shows a live preview on [b]ESC → Options → Mods[/b]
[*][b]Vehicle wear[/b] — optional [b]1% engine damage per km[/b] driven ([b]on[/b] by default)
[*][b]Per-vehicle mileage[/b] — total and trip odometer stored per save; press [b]R[/b] to reset trip
[*][b]Engine warning[/b] — check-light icon blinks red when engine health is [b]≤30%[/b]
[*][b]Mod options fix[/b] — player settings in vanilla PlayerPrefs; optional JSON file is for [b]smoothing[/b] only
[/list]


[b]Features[/b]

[list]
[*][b]Analog dial[/b] — procedural chrome dial, needle, digital readout, and scale labels; red zone at [b]75%[/b] of auto-scaled max
[*][b]Tachometer[/b] — RPM dial beside the speedometer (always on in analog mode)
[*][b]Fuel gauge[/b] — corner gauge on the instrument strip
[*][b]Engine check-light[/b] — tap to inspect; blinks when health is low
[*][b]Mileage[/b] — total km per vehicle instance plus resettable trip counter
[*][b]Numeric panel[/b] — compact green-on-dark speed readout
[*][b]km/h or mph[/b] — toggle in [b]ESC → Options → Mods → Speedometer[/b]
[*][b]Outdoor driving only[/b] — hidden on foot and indoors (configurable)
[*][b]Smooth needle[/b] — configurable display smoothing via optional JSON
[*][b]Pairs with Better Fines[/b] — see your speed while traffic enforcement mods are active
[/list]


[b]Options (ESC → Options → Mods)[/b]

[list]
[*][b]Display style[/b] — analog cluster or numeric panel
[*][b]Use mph[/b] — miles per hour instead of km/h
[*][b]Show in car[/b] — outdoor map only (default on)
[*][b]HUD size / offset[/b] — numeric mode only (50%–200%, position from screen corner)
[*][b]Vehicle wear[/b] — 1% engine damage per km driven (default [b]on[/b])
[/list]

Optional `speedometer_config.json` in your mod folder controls [b]smoothing[/b] only (advanced tuning).


[b]Requirements[/b]

[list]
[*]Big Ambitions EA [b]0.11 Experimental[/b]
[*][b]LIB BA Player Location[/b] — player position and vehicle speed
[/list]


[b]Development[/b]

Built with the official Big Ambitions Modding SDK. Source on GitHub (link above).

[b]Author:[/b] [url=https://github.com/capisoft-lib]capisoft-lib[/url] — community mod, not affiliated with Hovgaard Games.
