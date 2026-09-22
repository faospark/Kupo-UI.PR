# 3. 💬 Dialogue & Portrait Engine

## Speaker Name Prefix

`UI-Dialog.MessageSpeakerPrefix` (default `true`) — Prepends the speaker's name to the dialogue message text inside the message window, without modifying any game files.

- `UI-Dialog.SpeakerNameUppercase` (default `false`) — Transform the speaker name to UPPERCASE before prepending.
- `UI-Dialog.SpeakerNameNewLine` (default `false`) — Inserts a line break (new line) after the speaker prefix in dialogue boxes to prevent text overflow.
- `UI-Dialog.DialogueTextWrap` (default `true`) — Forces built-in text wrapping on dialogue text boxes to prevent horizontal overflow.
- `UI-Dialog.DialogueLineLengthLimit` (default `0`) — If greater than 0, forces dialogue text to wrap at this maximum character count per line. Useful when prepending speaker names to prevent text overflow.
- When the active language is Japanese, the separator changes from `": "` to `「` automatically.
- Guards against double-prefix if the setter fires twice on the same text.
- Works as an alternative to Classic Text Box Framework for displaying speaker names.

## Hide Speaker Tag Bubble

`UI-Dialog.HideSpeakerTag` (default `true`) — Hides the speaker name tag:

- For normal message windows, moves the `speker_root` bubble off-screen so the speaker tag is invisible but the underlying object remains active.
- For battle message windows, deactivates the left and right individual `speaker` tag GameObjects entirely.

> **Note:** This will conflict with older mods that use the speaker tag bubble as a portrait display.

## Speaker Portraits

`UI-Dialog.EnableSpeakerPortraits` (default `true`) — Dynamically injects a speaker portrait image inside the message window during dialogue sequences.

- **Portrait Directory Requirement**: Place portrait image files (`.png`, `.jpg`, `.dds`, etc.) inside a folder named `SpeakerPortraits/` (e.g., `Modules/System/SpeakerPortraits/` or `Modules/<ModFolder>/SpeakerPortraits/`). The `Modules/System/SpeakerPortraits/` directory is created automatically on first run. Portraits are resolved using the speaker ID (e.g., `SPEAKER_77.png`) or display name (e.g., `Cecil.png`).
- `UI-Dialog.FlipSpeakerPortraits` (default `true`) — Flip all injected portraits horizontally.
- `UI-Dialog.SpeakerPortraitsPadding` (default `0,0,0,0`) — Offset padding `left,top,right,bottom` in pixels to shrink and shift the injected portrait container.
- `UI-Dialog.SpeakerPortraitsTextOffset` (default `0`) — Offset (in pixels) for the dialogue text box (`lastText`) when speaker portraits are active. Supports `X` or `X,Y` format (e.g., `-75` or `-75,10`). Positive X moves right, positive Y moves up.
- Portrait images are cached in memory after first load.
- Uses the same folder priority as the main texture system.
- `Z - Diagnostics.PortraitLogging` (default `true`) — Logs portrait lifecycle and resolution details.
- **Note:** Injected speaker portraits are automatically disabled inside battle message windows.

## Menu Portraits Override (FF2, FF4, FF6)

In Final Fantasy 2, 4, and 6, character portraits are displayed in the main game menu. You can override these menu portraits by explicitly mapping them to your custom speaker portraits using `MenuPortraitMap.json` files.

### File Location

`MenuPortraitMap.json` can be placed in **any sub-folder under `Modules/`**. The plugin scans all of them recursively at startup and merges them.

```
<GameRoot>/Modules/
  System/
    SpeakerPortraits/
      MenuPortraitMap.json         ← recommended location
```

### Mapping Format

Inside `MenuPortraitMap.json`, define key-value pairs where the key is the menu portrait address or Speaker ID, and the value is the target Speaker ID/name or portrait image filename:

```json
{
  "FA_FF2_P001": "SPEAKER_01",
  "FA_FF2_P002": "SPEAKER_02",
  "FA_FF2_P003": "SPEAKER_03",
  "FA_FF2_P004": "SPEAKER_07",
  "FA_FF2_P005": "SPEAKER_23"
}
```

### Language & Game Scoping

You can limit portrait overrides to a specific language and/or game by adding `"Language"` and/or `"GameTag"` properties at the root of `MenuPortraitMap.json`:

```json
{
  "GameTag": "FF4",
  "Language": "Ja",
  "P003": "Rydia"
}
```

- If `"GameTag"` (e.g. `"FF1"`, `"FF2"`, `"FF3"`, `"FF4"`, `"FF5"`, `"FF6"`) is specified, the file will only be loaded when running that specific game.
- If `"Language"` is specified, the mappings in this file will only apply when playing the game in that language.
- Both scopes are optional and can be combined.

If mapped to a dialogue Speaker ID (like `SPEAKER_05`), the plugin will automatically resolve its display name from `speaker-names.json` (e.g., `"SPEAKER_05": "Kain"`) and search the BepInEx `SpeakerPortraits/` folders for either `SPEAKER_05.png` or `Kain.png`.

### Zero-Config Fallback (No JSON mapping needed)

If no mapping is defined in `MenuPortraitMap.json`, the plugin automatically falls back to searching for a custom portrait matching:

1. The full speaker ID (e.g. `FA_FF4_P001.png`)
2. The shorthand ID (e.g. `P001.png`)
3. The display name override in `SpeakerNames.json` / `speaker-names.json` (if any exists for that ID)

### Menu Portrait Aspect Ratio Preservation

Automatically preserves the aspect ratio of custom character portraits displayed on the main menu screen (by setting `preserveAspect = true` and bypassing the default `SetNativeSize` execution on the `/chara_rect/front/front_parent/charac_parent/chara_image` UI Image component). This ensures that custom high-resolution character portraits do not stretch or distort.

## Speaker Name Overrides

`SpeakerNames.json` (or `speaker-names.json` for compatibility) lets you register speaker IDs with display names and override speaker identity on a per-dialogue-key basis — all without touching game files.

### File Location

`SpeakerNames.json` or `speaker-names.json` can be placed in **any sub-folder under `Modules/`** — the plugin scans all of them recursively and merges every file it finds.

```
<GameRoot>/Modules/
  System/
    SpeakerPortraits/
      SpeakerNames.json         ← recommended filename and location
    FF2/
      SpeakerNames.json         ← game-specific (only used when running FF2)
  00-Mods/
    Amano Style TitleScreen/
      SpeakerNames.json         ← mod-specific
  01-UI-Themes/
    Darker UI/
      SpeakerNames.json         ← inside active theme pack
```

Files are loaded in **alphabetical path order**. When multiple files define the same key, the **last file wins** — so a file deeper in the folder hierarchy or later alphabetically takes priority.

### File Format

```json
{
  "speakers": {
    "SPEAKER_77": "Crewman",
    "SPEAKER_80": "Old Man"
  },
  "messageOverrides": {
    "E0001_00_001_a_01": {
      "speakerId": "SPEAKER_77",
      "speakerName": "Crewman"
    },
    "E0001_00_002_a_01": { "speakerName": "Old Man" }
  }
}
```

### Language & Game Scoping

You can limit speaker and message overrides to a specific language and/or game by adding `"Language"` and/or `"GameTag"` properties at the root of `SpeakerNames.json`:

```json
{
  "GameTag": "FF2",
  "Language": "Ja",
  "speakers": {
    "SPEAKER_81": "Dark Knight"
  }
}
```

- If `"GameTag"` (e.g. `"FF1"`, `"FF2"`, `"FF3"`, `"FF4"`, `"FF5"`, `"FF6"`) is specified, the file will only be loaded when running that specific game.
- If `"Language"` is specified, the overrides in this file will only apply when playing the game in that language.
- Both scopes are optional and can be combined.

### `speakers` — Register speaker IDs

Maps a speaker ID to a display name. **Always applied** when that speaker is active — overrides whatever name the game provides (not just a fallback for blank names).

| Key                                    | Value                        |
| -------------------------------------- | ---------------------------- |
| Internal speaker ID (e.g. `SPEAKER_77`) | Display name (e.g. `Crewman`) |

- Case-insensitive keys.
- Keys beginning with `_` are treated as comments and skipped.
- Applies to both the dialogue prefix text and portrait image lookup.

### `messageOverrides` — Override by dialogue key

Overrides the speaker ID and/or name for a **specific dialogue message key**. Takes the highest priority — beats both the game's data and the `speakers` block.

Each entry maps a dialogue key to an object with optional fields:

| Field         | Description                                                                         |
| ------------- | ----------------------------------------------------------------------------------- |
| `speakerId`   | Force a specific speaker ID for portrait lookup. Optional.                          |
| `speakerName` | Force a specific display name for the prefix and portrait-by-name lookup. Optional. |

Both fields are optional. You can provide just `speakerName` to relabel a line without changing portrait lookup, or just `speakerId` to redirect portrait resolution.

### Priority Order

When a dialogue line is displayed, the effective speaker name and ID are resolved in this order:

| Priority | Source                          | Condition                                        |
| -------- | ------------------------------- | ------------------------------------------------ |
| 1        | `messageOverrides[dialogueKey]` | Most specific — wins everything                  |
| 2        | `speakers[speakerId]`           | Always applied when the speaker ID is registered |
| 3        | Game's own speaker text         | Used as-is if nothing above matches              |

### How to find a speaker ID or dialogue key

Enable `Z - Diagnostics.MessageSpeakerPrefixLogging = true` in the BepInEx config, then trigger the dialogue line. Look for a log entry like:

```
[MessageSpeakerPrefix] Dialogue matched. Key: 'E0001_00_001_a_01', SpeakerID: 'SPEAKER_77', SpeakerName: '(null)', Message: '...'
```

- `Key` → use as a `messageOverrides` key
- `SpeakerID` → use as a `speakers` key

### Portrait images

Portrait files are resolved using the **effective** speaker ID and name after overrides are applied. Drop either into the `SpeakerPortraits` folder:

- `SPEAKER_77.png` — matched by speaker ID
- `Crewman.png` — matched by display name

## Dialogue Font Size

`UI-Dialog.DialogueFontSize` (default `36`) — Enforces a fixed font size on both the message text and speaker text components inside `MessageWindowView`.

- Set to an integer (e.g. `36`, `40`, `48`) to apply a specific size.
- Set to `Auto` to use the font's declared size in-game (effectively disables enforcement).
- The patch also forces `resizeTextForBestFit` to `false` on dialogue text to prevent the game from overriding the size.
- Works independently of `MessageSpeakerPrefix` — neither needs to be enabled for the other to function.
