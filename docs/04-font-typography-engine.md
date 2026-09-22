# 4. 🔤 Font & Typography Engine (`fontconfig.json`)

This plugin includes a two-phase font mapping and replacement utility.

## Phase 1 — Diagnostic Logging

When the game initializes fonts, `[FontMap]` log entries are written to `BepInEx/LogOutput.log`:

```
[Info   :KupoUI.PR] [FontMap] FontType=Font09 | Language=En | FontName=PIXELREMASTERFONT.ttf | LineSpace=0.66 | Font=
```

This identifies which `FontType` enum value corresponds to which language and default asset.

- `Z - Diagnostics.LogFontMapping` (default `false`) — Enable this diagnostic.

## Phase 2 — Custom Font Swap

`FontSwap.Enabled` (default `false`) — Enable font swapping. Once enabled, fonts are configured via `fontconfig.json`.

### File Locations

```
<GameRoot>/Modules/System/
  fontconfig.json         ← your active font configuration
  font-help.txt           ← auto-generated help guide (contains baseline defaults at the bottom)
```

Both files are created automatically on first startup.

### Configuration File Format

The mapping file supports both **simple string values** and **object-based values**.

```json
{
  "En": {
    "Font01": { "FontName": "Dissidia", "LineSpace": 0.90, "YOffset": 4 },
    "Font07": { "FontName": "Dissidia", "LineSpace": 0.90, "YOffset": 4 },
    "Font08": { "FontName": "pix Chicago", "FontSize": 26, "LineSpace": 1.2, "YOffset": 4 },
    "Font10": { "FontName": "pix Chicago", "FontSize": 26, "LineSpace": 1.2, "YOffset": 4 }
  }
}
```

| Field       | Description                                                                                      |
| ----------- | ------------------------------------------------------------------------------------------------ |
| `FontName`  | Font family name (e.g. `"Segoe UI"`, `"Consolas"`). Required.                                    |
| `LineSpace` | Line height factor (e.g. `1.2`). Adjust if your font appears cramped or overflows dialogue boxes. |
| `YOffset`   | Vertical offset in pixels (e.g. `2.0` to adjust upward, `-1.5` to adjust downward). Optional.    |

### Language-Specific Configuration Styles

#### Style A — Root-Level Language Specifier (single-language mods)

```json
{
  "Language": "Pt",
  "Font01": { "FontName": "PortugueseFont" },
  "Default": "PortugueseFallbackFont"
}
```

#### Style B — Nested Language Blocks (multi-language mods)

```json
{
  "Pt": { "Font01": { "FontName": "PortugueseFont" } },
  "Ja": { "Font01": { "FontName": "JapaneseFont" } }
}
```

#### Style C — Flat Key Suffixes

```json
{
  "Font01": { "FontName": "EnglishFont" },
  "Font01_Ja": { "FontName": "JapaneseFont", "LineSpace": 0.83 },
  "Default_Ja": "JapaneseFallbackFont"
}
```

### Fallback Lookup Order

When looking up a font for a specific `FontType` and language:

1. Specific FontType + Specific Language (e.g. `Font01_Ja` or nested `Ja` → `Font01`)
2. Specific FontType global fallback (e.g. `Font01`)
3. `Default` + Specific Language (e.g. `Default_Ja` or nested `Ja` → `Default`)
4. `Default` global fallback

### Supported Languages

`En`, `Ja`, `Fr`, `De`, `It`, `Ru`, `Pt`, `Th`, `Ko`, `Zht`, `Zhc`

### Enabling the Swap

1. Open `BepInEx/config/faospark.kupoui.pr.cfg`.
2. Set `FontSwap.Enabled` to `true`.
3. Restart the game.

> Custom fonts are cached in memory upon first load — zero performance impact during scene transitions.

### Note for Linux & Steam Deck Users (via Proton)

To use custom system fonts when running the game on Linux or Steam Deck via Proton:

1. Locate your game's Wine prefix (compatdata directory), e.g.:
   `.../SteamApps/compatdata/<AppID>/pfx/drive_c/windows/Fonts/`
   _(Where `<AppID>` is the Steam Application ID of the specific Pixel Remaster game, e.g. `377840` for Final Fantasy II)_.
2. Copy your custom `.ttf` or `.otf` file into the `Fonts` directory inside the prefix.
3. In `fontconfig.json`, configure `"FontName"` using the exact **Font Family Name** of the font (e.g. `"Segoe UI"`), not the file name.
