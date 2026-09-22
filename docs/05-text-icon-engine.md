# 5. 📝 Text & Inline Icon Engine

Like `ObjectConfig.json`, you can place files named `TextConfig.json` under the `Modules/` directory (`00-Mods/`, `System/`, or inside your active category pack folder). They are parsed additively at startup to override in-game menu texts, buttons, names, and dialogs.

This is highly useful for:
- **Partial Re-translations**: Safely swap specific dialogue lines or interface text database-wide without needing full language localization files or bundle-packing.
- **Menu Option Renames**: Modify or customize specific menu options, labels, or screen headers (e.g. renaming "Item" to "Bag" or "Status" to "Stats") by targeting their database keys or active UI GameObject hierarchies.

## TextConfig.json — Data-Driven Text Customization

### File Format

`TextConfig.json` files support:

1. **`Language`**: (Optional) Declared at the file root level to scope all rules inside this file to a specific game language.
2. **`texts`**: A simple key-value dictionary (`"Key": "ReplacementText"`) to quickly replace localization strings by their database ID (e.g. `MSG_SYSTEM_002`) or original string.
3. **`objects`**: An array of GameObject override rules to replace the text of specific UI elements by their path/name hierarchy.

### Object Fields

Each entry inside the `"objects"` array supports:

| Field                | Required | Description                                                                                                                                             |
| -------------------- | -------- | ------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `"TargetObjectName"` | No\*     | Exact name of the target `GameObject` to match (e.g., `"value_text"`). _Either `TargetObjectName` or a key mapping is required to identify the target._ |
| `"TargetPath"`       | No       | Transform hierarchy path suffix to uniquely identify the GameObject (e.g., `"LocationParent/location/value_text"`).                                     |
| `"SceneName"`        | No       | Restricts this rule to a specific active scene (case-insensitive).                                                                                      |
| `"OriginalText"`     | No       | If set, the rule is only applied if the target's current text matches this string.                                                                      |
| `"NewText"`          | **Yes**  | The replacement text string to write.                                                                                                                   |

### Example `TextConfig.json`

```json
{
  "Language": "Ja",
  "texts": {
    "MSG_SYSTEM_002": "HELLO WORLD",
    "MSG_SYSTEM_022": "戻る",
    "Confirm": "はい"
  },
  "objects": [
    {
      "TargetObjectName": "value_text",
      "TargetPath": "LocationParent/location/value_text",
      "SceneName": "Title",
      "OriginalText": "Tower of Worship",
      "NewText": "別のテキスト"
    }
  ]
}
```

### How to Find Text Paths and Keys (Diagnostics)

To easily identify the correct paths and localization keys for your `TextConfig.json` modifications:

1. Open `BepInEx/config/faospark.kupoui.pr.cfg`.
2. Enable `Z - Diagnostics` -> `LogAllTexts`:
   ```ini
   LogAllTexts = true
   ```
3. Boot the game and navigate to the screens you wish to mod.
4. Check BepInEx console output or `BepInEx/LogOutput.log` for logs prefixed with `[TextLog]`:

   ```
   [Info   :KupoUI.PR] [TextLog] Path: '../ui_root/location_text' | Key: 'MSG_SYSTEM_002' | Value: 'Go Back!'
   ```

   - Use the **Path** value for `TargetPath` (strip the leading `../` segment).
   - Use the **Key** value for the `"texts"` key-value dictionary.
   - Use the **Value** for `"OriginalText"` filtering.

### Language & Game Scoping

You can limit configuration files (`TextConfig.json`, `ObjectConfig.json`, and `IconsConfig.json`) to a specific language and/or game by adding `"Language"` and/or `"GameTag"` parameters at the root level:

```json
{
  "GameTag": "FF1",
  "Language": "Ja",
  "texts": {
    "Confirm": "はい"
  }
}
```

- If `"GameTag"` (e.g. `"FF1"`, `"FF2"`, `"FF3"`, `"FF4"`, `"FF5"`, `"FF6"`) is specified, the file will only be loaded when running that specific game.
- If the `"Language"` parameter is set, the overrides will only apply when that language is active in the game's settings.
- Both scopes are optional and can be combined.

Supported language values:

- `En` (English)
- `Ja` (Japanese)
- `Fr` (French)
- `De` (German)
- `It` (Italian)
- `Ru` (Russian)
- `Pt` (Portuguese)
- `Th` (Thai)
- `Ko` (Korean)
- `Zht` (Traditional Chinese)
- `Zhc` (Simplified Chinese)

---

## IconsConfig.json — Custom Rich Text Inline Icons

You can define custom icon tags (e.g. `<IC_BAG>`, `<IC_ARMOR>`, `<IC_CUSTOM>`) in your `TextConfig.json` or in dialogue strings, and map them to custom PNG files. The plugin will automatically parse these tags in standard `Text` components, replace them with spacers, and dynamically render custom sprites on-screen.

### File Format

Create `IconsConfig.json` inside the `Modules/System/` folder. The file maps the tag name to the filename of the PNG file located inside `Modules/System/Icons/`:

```json
{
  "IC_BAG": "bag.png",
  "IC_ARMOR": "armor.png",
  "IC_CUSTOM": "my_icon.png"
}
```

- **Sprites Location**: Save the referenced `.png` sprite files under `Modules/System/Icons/` (e.g., `Modules/System/Icons/bag.png`).
- **Sizing**: Sprites are rendered at `12x12` pixels in size.
- **Vertical Alignment**: Icons are automatically offset vertically relative to the text line's baseline to align beautifully with the characters.

### Language-Agnostic Icon Injection (e.g. for Inventory Items)

Normally, overriding an item name to add a custom icon requires specifying the full name in your config (which is language-bound):

```json
  "texts": {
    "MSG_ITEM_NAME_34": "<IC_ETHER>Ether"
  }
```

To make icon injection language-agnostic, you can configure the value to consist **solely of the icon tag**:

```json
  "texts": {
    "MSG_ITEM_NAME_34": "<IC_ETHER>"
  }
```

When an override consists of only a tag (e.g., `<IC_ETHER>`), the plugin will automatically strip any existing native icon tag from the in-game text and prepend your custom icon tag while **preserving the original translated item name**. This allows you to apply custom icons globally without redefining item names for every language.

### Performance & Texture Atlases

Because inline text icons are rendered frequently (especially when scrolling lists like the inventory or magic menus), loading and drawing them as individual textures can cause severe performance lag and high draw call overhead.

To solve this, **KupoUI.PR automatically packs all registered custom icons into unified texture atlases at startup**:

- **Automatic Grouping**: Icons are split into a **point-filter** atlas (for pixel art / textures ≤ 32px) and a **bilinear-filter** atlas (for high-resolution icons) to ensure optimal filtering.
- **Batch Rendering**: Draw calls are merged by Unity since all sprites share the same underlying atlas textures, enabling smooth 60+ FPS scrolling.
- **Startup Caching**: The generated atlases and a layout index are written to a `.cache/` folder under your active `Modules/` directory:
  - `Modules/.cache/icons_atlas_<GameTag>_point.png`
  - `Modules/.cache/icons_atlas_<GameTag>_linear.png`
  - `Modules/.cache/icons_atlas_<GameTag>.json`
- **Instant Loading**: Subsequent game launches load the pre-packed atlas PNGs and layout metadata directly (taking only a few milliseconds) and bypass reading individual icon PNGs.
- **Smart Invalidation**: The index saves the exact file modification timestamps of all source icons. If you edit, add, or remove any icon or config file, the cache is automatically invalidated and rebuilt on the next startup. You can also delete the `.cache/` folder to force a clean rebuild.
- **Seamless Fallback**: If atlas creation fails for any reason (e.g., Unity engine or platform constraint), the plugin gracefully falls back to using individual sprites.

### Disable Item Dimming

`UI.DisableItemDimming` (default `false`) — Forces all item list icons and text labels (in main menu item lists, battle item/info lists, and shop views) to display at full color, ignoring the gray dim tint applied by the game to unusable or un-equipable items.
