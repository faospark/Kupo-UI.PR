# 6. 🛠️ Logging & Utility Engine

## Startup Mod Loader & Texture Conflict Detection

At startup, the plugin automatically scans `00-Mods/` and logs a summary of every active mod:

```
[Info   :KupoUI.PR] [ModLoader] Loaded 2 mod(s) from 00-Mods: FF2 Pixel Keeper, DarkerUI
```

It then performs a cross-source texture conflict analysis and warns whenever multiple distinct sources (Mod A vs. Mod B, or a mod vs. `System/`) provide a texture that resolves to the exact same key:

- **Loose files** (not under `GameAssets/`) are compared by normalized filename without extension.
- **`GameAssets/` files** are compared only by their full addressable path key (e.g. `GameAssets/Serial/Res/Chara/Face/FA_FF2_P001/Default_00`). This means multiple different character subfolders within the same mod never trigger false positives.

```
[Warning:KupoUI.PR] [ModLoader] Texture conflict detected for 'window_frame':
[Warning:KupoUI.PR]   - [Mod 'DarkerUI'] 00-Mods\DarkerUI\window_frame.png
[Warning:KupoUI.PR]   - [Mod 'FF2 Pixel Keeper'] 00-Mods\FF2 Pixel Keeper\window_frame.png
```

This check runs automatically at every startup and hot-reload, so you always see an up-to-date conflict report.

> [!NOTE]
> **System Speaker Portraits Exclusion**: Bundled base speaker portraits located under `System/` (such as `System/FF2/SpeakerPortraits/` or `System/SpeakerPortraits/`) are intentionally excluded from texture conflict detection. Because mods placed in `00-Mods/` are designed to override default system portraits, this exclusion prevents false-positive conflict warning logs while ensuring genuine mod-vs-mod conflicts (e.g. Mod A vs Mod B) are still highlighted.

## Utility Settings

### Disable Mouse Cursor

`Utility.DisableMouseCursor` (default `false`) — Hides the OS mouse cursor inside the game window using the Unity `Cursor` API.

### Force VSync

`Utility.ForceVSync` (default `false`) — Forces `QualitySettings.vSyncCount = 1` and `Application.targetFrameRate = -1` on startup, and intercepts any game writes that would override these values.

## Developer Diagnostic Logging Modes

Dedicated diagnostic toggles available under `Z - Diagnostics` in the configuration file (`BepInEx/config/faospark.kupoui.pr.cfg`):

- `TextureLogger`: Texture discovery (`Discoveries`), resolution (`Resolutions`), and miss (`Misses`) logging modes.
- `LogFontMapping`: Log font parameter and instance details to identify `FontType` mappings.
- `MessageSpeakerPrefixLogging`: Log dialogue speaker name replacements and matches.
- `LogAllTexts`: Log all assigned `UnityEngine.UI.Text` strings to trace UI paths and keys.
- `IconLogging`: Log inline custom rich text icon matches and sprite swaps.
- `PortraitLogging`: Log speaker portrait lifecycle and resolution details.

## Optional Dependencies

KupoUI.PR does not hard-reference `Memoria.FFPR`, `Magicite`, or `FFPR_Fix`. At runtime, it checks loaded assemblies and logs whether those mods are present, enabling future integration paths without breaking standalone execution.
