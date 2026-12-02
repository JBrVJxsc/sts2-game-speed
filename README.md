# Game Speed

A Slay the Spire 2 mod that adds a **Game Speed** row right under **Fast Mode** in Settings → General, using the
same left/right selector as Screenshake: **1x · 1.5x · 2x · 3x · 4x · 5x**.

## How it works

The mod scales Godot's `Engine.TimeScale`, the clock that every `SceneTreeTimer` (the game's `Cmd.Wait`), tween,
animation and `_Process` runs on. The whole game plays faster in the same order:

- Nothing is skipped. No banners are hidden and no effects are removed.
- Nothing is reordered. Card effects and enemy actions resolve exactly as in vanilla.
- Nothing plays for you. There's no auto end turn and no auto clicking.
- No per-animation tuning.

Audio keeps its pitch. Godot's `time_scale` "does not affect audio playback speed".

### Hit-stop

The game's only other writer of `Engine.TimeScale` is `NHitStop`, the freeze-frame on heavy hits. It drops the
clock to 0.1 and eases back to a hard-coded 1.0, which would silently reset any speed-up after the first big
hit. `HitStopPatch` scales its value by the chosen speed instead, so the freeze keeps its shape and finishes at
exactly the selected speed. No polling or watchdog is needed.

### Fast Mode

The vanilla Fast Mode checkbox is untouched. The two stack: Fast Mode chooses the game's shorter set of wait
durations, and Game Speed plays them back faster.

## Settings and uninstalling

The chosen speed is stored in `<user data>/mod_configs/GameSpeed.json`, the folder BaseLib uses for mod configs.
The game's own `prefs.save` is never written. Remove the mod and the game is exactly as it was, at normal speed. A
missing or corrupt settings file means 1x. "Reset to defaults" in Settings resets the game's own settings and
leaves Game Speed as it is.

## Languages

The row label is translated into all 17 languages the game ships. The values (`1.5x`) are numbers and aren't
localized, matching the game's own numeric settings.

## Building

The build needs three assemblies from your game install. They are the game's own files, so they aren't in this
repo:

```
<Steam>/steamapps/common/Slay the Spire 2/data_sts2_<platform>/
    sts2.dll  GodotSharp.dll  0Harmony.dll
```

Copy them into `./lib/` (gitignored) or pass `-p:Sts2DataDir=<that folder>`. You need the .NET 9 SDK.

The selector is a C# Godot node (`GameSpeedPaginator : NPaginator`), so the build runs `Godot.SourceGenerators`
4.5.1, the version the game was built with, to emit the glue Godot needs to call its overrides.
`GodotPluginsInitializer` is disabled because it would emit the game executable's own engine entry point.

## Installing

Copy the `GameSpeed` folder (`GameSpeed.dll` + `GameSpeed.json`) into
`<Steam>/steamapps/common/Slay the Spire 2/mods/` and restart the game, or subscribe on the Steam Workshop.

- `./package.sh`: clean build, run the tests, then stage `dist/GameSpeed/` and `dist/GameSpeed-<version>.zip`.
- `./deploy.sh`: build and copy to a Steam Deck over SSH (`DECK=deck@<host>`, default `deck@steamdeck.local`).
- `workshop/publish.sh`: upload `dist/GameSpeed` to the Workshop with SteamCMD.

## Tests

```sh
cd tests && dotnet test
```

These cover the speed steps and labels (culture-independent), index clamping, the hit-stop math (it ends at the
chosen speed and keeps its relative depth), the settings file (missing, corrupt, round-trip, atomic write, stable
key) and the row label in every language.

## License

MIT. See `LICENSE`. Not affiliated with Mega Crit.
