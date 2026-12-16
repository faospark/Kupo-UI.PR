# 1. 🎨 Texture & Theme Engine

The custom texture system makes installing and developing UI and button prompt mods incredibly straightforward.

## Key Benefits

- **Zero Bundle Editing**: You no longer need to unpack, edit, and repack the game's Unity `.bundle` files for UI elements.
- **Drop-in Folders**: UI themes, custom frames, backgrounds, cursors, and button prompts can simply be placed inside a named folder under their respective category (e.g., `01-UI-Themes/Darker UI/` or `05-Button-Prompts/0 PS5/`).
- **Asset Name Matching**: Simply name your custom asset files (`.png`, `.dds`, etc.) to match the internal name of the in-game texture or sprite you want to replace (e.g., naming your file `window_frame.png` will override the game's `window_frame` asset).
- **Collision Prevention**: To resolve conflicts where different game assets share identical filenames (e.g., multiple `Default_00.png` portrait files across different character directories), KupoUI.PR supports **path-based overrides** using relative `GameAssets/` paths to target specific assets precisely.

## Folder Layout

The texture root is fixed to:

```
<GameRoot>/Modules/
```

Recommended structure created automatically on first run:

```
<GameRoot>/
  Modules/
    .cache/               ← auto-generated texture atlas cache
    00-Mods/              ← active custom mods
      Amano Style TitleScreen/
        ObjectConfig.json
        TitleLogoImage.png
        TitleLogoImage_EN.png
      FF2 DFFOO Portraits/
        SpeakerPortraits/
          SPEAKER_01.png   ← Firion
          SPEAKER_02.png   ← Maria
          SPEAKER_03.png   ← Guy
      FF2 Pixel Keeper/
      FF2 Total Hell/
    01-UI-Themes/         ← full UI theme packs
    02-UI-Frames/         ← UI frame texture packs
    03-UI-BgColor/        ← UI background color packs
    04-UI-Cursors/        ← cursor texture packs
    05-Button-Prompts/    ← button prompt texture packs
    System/               ← cross-game fonts & global configurations
      fontconfig.json     ← custom font mapping
      TextConfig-sample.json
      Icons/              ← custom inline text icons
      FF2/
        SpeakerPortraits/
          MenuPortraitMap.json ← character portrait mapping for FF2
```

Within each numbered folder you can create named sub-folders (packs). The active pack for each category is selected via the corresponding config key (e.g. `UIThemesFolder = Darker UI` selects `01-UI-Themes/Darker UI/`). An empty value means no pack is selected for that category.

The `System/` folder is auto-created on first run. Place textures that apply to all six games directly inside `System/`, or inside the matching game-tag sub-folder (e.g. `System/FF2/`) to target a specific game. Speaker portraits belong in `System/SpeakerPortraits/`.

> [!NOTE]
> **Migrating from `Shared/`**: The `Shared/` folder has been renamed to `System/`. If an existing `Modules/Shared/` folder is detected on startup, the plugin will automatically copy its contents into `Modules/System/` and log a warning. Rename the folder manually to suppress this message on future runs.

## Lookup Priority

Priority is highest to lowest:

1. `05-Button-Prompts/<ButtonPromptsFolder>`
2. `04-UI-Cursors/<CursorsFolder>`
3. `03-UI-BgColor/<UIBgColorFolder>`
4. `02-UI-Frames/<UiFramesFolder>`
5. `01-UI-Themes/<UIThemesFolder>`
6. `00-Mods/`
7. `00-Mods/<GameTag>/` (e.g. `00-Mods/FF2/`)
8. `00-Mods/System/`
9. `<GameTag>/` (root-level game-tag folder, if present)
10. `System/<GameTag>/` (e.g. `System/FF2/`)
11. `System/` (cross-game, lowest priority)

Use the file name **without extension** to match the in-game texture/sprite name (e.g. `window_frame.png` replaces the asset named `window_frame`).

## Ignoring / Game-Tag / Blocking Folders

- **Category Folder Scoping**: For category folders (`01-UI-Themes`, `02-UI-Frames`, `03-UI-BgColor`, `04-UI-Cursors`, `05-Button-Prompts`), configuration `.json` files (`ObjectConfig.json`, `TextConfig.json`, `IconsConfig.json`, `SpeakerNames.json`, `MenuPortraitMap.json`) are **only** loaded from the specified active pack folder (e.g. `UIThemesFolder = MyTheme`). Inactive pack folders under these 5 categories are skipped, preventing unselected themes or frames from conflicting with mods in `00-Mods/` or `System/`.
- **Blocked Folders**: If any directory/folder in a file's path starts with the word `block` (case-insensitive, e.g., `block-mod`, `blockUI`, `block_portraits`), the plugin will completely ignore and skip loading any files (textures, configs, portraits) from that folder and its subdirectories. Use this prefix to temporarily disable mods or assets without deleting them.
- **Game-Tag Folders**: If a configuration file (`SpeakerNames.json` / `speaker-names.json`, `MenuPortraitMap.json`, `ObjectConfig.json`, `TextConfig.json`, `IconsConfig.json`) or portrait image is located under a game-tag sub-folder (e.g., `FF1`, `FF2`, `FF3`, `FF4`, `FF5`, `FF6`) that does not match the game currently running, it will be skipped entirely.

## Path-Based Overrides

Many FFPR assets share the same file name across different bundles (e.g. `Default_00.png` used in multiple portrait folders). To avoid collisions, KupoUI.PR supports path-based resolution for files placed under a `GameAssets/` folder within any mod folder.

- If a replacement file path contains a `GameAssets/…` segment, it is indexed by its full relative path (no extension), not by name alone.
- At runtime, when the game loads an address like `Assets/GameAssets/…`, KupoUI.PR resolves to the exact matching replacement first.
- Name-only matching still works as a fallback.

**Example — FF2 portrait:**

- In-game address: `Assets/GameAssets/Serial/Res/Chara/Face/FA_FF2_P001/Default_00.png`
- Replacement file: `<GameRoot>/Modules/00-Mods/GameAssets/Serial/Res/Chara/Face/FA_FF2_P001/Default_00.png`

## Prefabs & Battle Background Support

> [!IMPORTANT]
> **Battle backgrounds in Final Fantasy Pixel Remaster are now fully replaceable and moddable without Bundle editing!**
> Since battle background assets are stored inside Unity `.prefab` containers, the plugin tracks these nested references at runtime. You can easily override background textures/sprites without needing to modify the `.prefab` assets directly.

If a texture/sprite is referenced inside a `.prefab` addressable, the mod tracks it and resolves it using three container-aware rules to keep your directories clean (note: runtime addresses omit the `.prefab` extension):

1. **Folder-Matching Containers:** If the texture name matches the containing directory name (e.g. texture `BG_FF4_01` inside `BG_FF4_01/BgPrefab`), the redundant parent directory and prefab segments are simplified. This makes replacing standard battle backgrounds extremely straightforward:
   - In-game address: `Assets/GameAssets/Serial/Res/Battle/Background/BG_FF4_01/BgPrefab` (texture: `BG_FF4_01`)
   - Replacement file: `<GameRoot>/Modules/00-Mods/GameAssets/Serial/Res/Battle/Background/BG_FF4_01.png`
2. **Generic Prefabs:** If the prefab file is a generic wrapper named `BgPrefab`, the `BgPrefab` segment is omitted:
   - In-game address: `Assets/GameAssets/Serial/Res/Battle/Background/BG_FF4_01/BgPrefab` (texture: `BG_FF4_01_diffuse`)
   - Replacement file: `<GameRoot>/Modules/00-Mods/GameAssets/Serial/Res/Battle/Background/BG_FF4_01/BG_FF4_01_diffuse.png`
3. **Standard Prefabs:** For standard nested prefabs, the prefab name is included in the subfolder namespace to prevent texture name collisions:
   - In-game address: `Assets/GameAssets/Serial/Res/UI/SomePrefab` (texture: `window_frame`)
   - Replacement file: `<GameRoot>/Modules/00-Mods/GameAssets/Serial/Res/UI/SomePrefab/window_frame.png`

> [!NOTE]
> **Multi-Layer, Animated, Shader & VFX Battle Prefabs (FF1–FF6):** In addition to standard `SpriteRenderer` backgrounds, KupoUI.PR inspects all renderer `Material` shader texture slots (including secondary animation/gradient textures like `BG_FF5_*_Animtex` and `gradationmap1`/`gradationmap2`), sprite/texture arrays on background and `Battle/Effect` components (such as `BackgroundSpriteSwitcher` and spell/summon/particle prefabs), and runtime `BattleBackgroundController` material/multi-sprite overlay textures. Original texture wrap modes (`Repeat`, `Mirror`, etc.) are automatically preserved on battle prefabs unless explicitly overridden in sidecar `.json` metadata.

## Sidecar Metadata (.json)

Place a `.json` file next to any replacement texture with the same base name to override sprite properties. All fields are optional — only include what you need.

**Example:**

```
Default_00.png
Default_00.json
```

```json
{
  "width": 112,
  "height": 144,
  "pixelsPerUnit": 100,
  "filterMode": "Point",
  "wrapMode": "Repeat",
  "wrapModeU": "Repeat",
  "wrapModeV": "Repeat",
  "pivot": "0.5,0.5",
  "border": "0,0,0,0",
  "rectX": 0,
  "rectY": 16,
  "flipHorizontal": false,
  "preserveAspect": true,
  "scale": 1.0,
  "offsetX": 0.5,
  "offsetY": -0.8,
  "spriteWidth": 36,
  "spriteHeight": 56,
  "spriteRectX": 0,
  "spriteRectY": 0,
  "spriteOffsetX": 0.0,
  "spriteOffsetY": -28.0
}
```

| Field                                         | Description                                                                                                              |
| --------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------ |
| `width`                                       | Logical source width used to calculate replacement sprite scale.                                                         |
| `height`                                      | Logical source height used to calculate replacement sprite scale.                                                        |
| `pixelsPerUnit`                               | Direct sprite PPU override (takes priority over auto scale calculation).                                                 |
| `filterMode` / `filterType`                   | Filter override: `Point`, `Bilinear` (or `Linear` alias), or `Trilinear`. String mode takes priority over `pointFilter`. |
| `pointFilter`                                 | Legacy boolean shorthand: `true` = `Point`, `false` = `Bilinear`.                                                        |
| `wrapMode` / `wrap_mode`                      | Global wrap mode: `Clamp`, `Repeat`, `Mirror`, `MirrorOnce`. Default: `Clamp`.                                           |
| `wrapModeU` / `wrapModeX` / `wrap_mode_u/x`  | Horizontal (U/X axis) wrap mode override: `Clamp`, `Repeat`, `Mirror`.                                                   |
| `wrapModeV` / `wrapModeY` / `wrap_mode_v/y`  | Vertical (V/Y axis) wrap mode override: `Clamp`, `Repeat`, `Mirror`.                                                     |
| `repeatX` / `repeat_x`                        | Boolean shorthand for horizontal tiling: `true` = `"Repeat"`, `false` = `"Clamp"`.                                       |
| `repeatY` / `repeat_y`                        | Boolean shorthand for vertical tiling: `true` = `"Repeat"`, `false` = `"Clamp"`.                                         |
| `pivot`                                       | Normalized sprite anchor `"x,y"` (0–1). E.g. `"0.5,0.5"` = center, `"0,0"` = bottom-left.                               |
| `border`                                      | 9-slice border in pixels `"left,bottom,right,top"`. Use `"0,0,0,0"` to strip an inherited border.                        |
| `rectX`                                       | Pixel X offset within the replacement texture (source UV position, not screen position).                                 |
| `rectY`                                       | Pixel Y offset within the replacement texture. Useful for sprite sheets.                                                 |
| `flipHorizontal` / `flipX`                    | Flip the replacement texture horizontally.                                                                               |
| `preserveAspect`                              | Bilinear-scale custom sprite to best-fit inside the original bounding rect, padded with transparency. Prevents cropping. |
| `scale`                                       | Extra multiplier applied on top of the `preserveAspect` best-fit (e.g. `0.8` = 80%, `1.5` = 150%).                       |
| `offsetX`                                     | Shift custom sprite renderer position inside the battle frame horizontally (positive = right, negative = left).          |
| `offsetY`                                     | Shift custom sprite renderer position inside the battle frame vertically (positive = up, negative = down).               |
| `spriteWidth`                                 | Logical display width for sprite-specific layout (takes precedence over `width` in UI and Bestiary screens).             |
| `spriteHeight`                                | Logical display height for sprite-specific layout (takes precedence over `height`).                                      |
| `spriteRectX`                                 | Pixel X offset within the replacement texture specific to the sprite rect.                                               |
| `spriteRectY`                                 | Pixel Y offset within the replacement texture specific to the sprite rect.                                               |
| `spriteOffsetX`                               | Sizing layout offset X (takes precedence over `offsetX`).                                                                |
| `spriteOffsetY`                               | Sizing layout offset Y (takes precedence over `offsetY`).                                                                |

> **Automatic UI Texture Tiling:** When `wrapMode` (or per-axis U/V wrap modes) is set to `Repeat` or `Mirror` in sidecar metadata, KupoUI.PR automatically configures `UnityEngine.UI.Image` to `Image.Type.Tiled` and recalculates `uvRect` for `RawImage` components at render time (`OnPopulateMesh`). Outer 9-slice borders are cleared to `0,0,0,0` unless an explicit `border` inset is declared in metadata, preventing edge-stretching artifacts. Native game UI elements (e.g. save slot thumbnails, UI masks) without custom tiling sidecars are protected and rendered normally.

## Texture Formats & Filter Modes

**Supported formats:** `png`, `jpg`, `jpeg`, `tga`, `dds` (DXT1, DXT5, uncompressed RGBA32. Note: DDS textures require `Utility.EnableDDSTextures = true` in your BepInEx config).

**Filter mode behavior:**

- Default is Bilinear.
- Point filtering is applied automatically if the replacement file is inside a folder named `Pixel` or `Pixels` (at any depth).
- For path-based `GameAssets/…` overrides, prefer sidecar `filterMode` metadata when the folder convention is not practical.

## Hot-Reload

When `Utility.EnableTextureHotReload` is `true`, file-system changes inside the `Modules/` folder trigger an automatic texture index rebuild. Rebuilds are debounced by `TextureHotReloadDebounceMs` (default 350 ms) to avoid repeated rebuilds while copying many files.

## Texture Logger

Controlled by `Z - Diagnostics.TextureLogger`. Categories:

- `Discoveries` — unique texture names seen from sprite/texture hooks.
- `Resolutions` — unique names that successfully map to a replacement file.
- `Misses` — names that were looked up but found no replacement. Optional; can be noisy.

Set to `All` to enable all categories, or use a comma-separated list (e.g. `Discoveries,Resolutions`).
