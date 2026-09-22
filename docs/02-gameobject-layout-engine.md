# 2. 📐 GameObject & Layout Engine (`ObjectConfig.json`)

Manipulate Unity GameObjects at runtime (position, rotation, scale, active state, text properties) without writing C# — just drop an `ObjectConfig.json` file anywhere inside `Modules/` (`00-Mods/`, `System/`, or your active category pack folder).

The plugin scans `ObjectConfig.json` files under `Modules/` on startup. Configuration files inside category folders (`01-UI-Themes`–`05-Button-Prompts`) are loaded **only** from the currently active pack folder. Files placed inside `System/FF1`–`FF6` sub-folders are filtered to the detected game, so only the matching game's rules are applied.

## Folder Placement

```
<GameRoot>/
  Modules/
    00-Mods/
      Amano Style TitleScreen/
        ObjectConfig.json   ← picked up
    01-UI-Themes/
      Darker UI/
        ObjectConfig.json   ← picked up (only if UIThemesFolder = Darker UI)
      Demake UI/
        ObjectConfig.json   ← skipped (not active theme)
    System/
      ObjectConfig.json     ← picked up (applies to all games)
      FF2/
        ObjectConfig.json   ← picked up only when running FF2
```

## File Format

```json
{
  "objects": [
    {
      "TargetObjectName": "main_menu",
      "TargetPath": "RootObject/menu_canvas/ui_root/notch_root/title(Clone)/content_root/menu/main_menu",
      "Position": { "x": -730, "y": 580, "z": 0 },
      "Scale": { "x": 0.9, "y": 0.9, "z": 1.0 }
    },
    {
      "TargetObjectName": "last_text",
      "TargetPath": "RootObject/menu_canvas/ui_root/notch_root/title(Clone)/content_root/start/last_text",
      "FontSize": 40,
      "TextColorWhite": true,
      "DisableShadow": true
    }
  ]
}
```

The `objects` array can contain as many entries as you need, spread across one file or multiple files in different mod folders.

## Fields

| Field                      | Required | Description                                                                                                                                                                                                                                                                                                                                                           |
| -------------------------- | -------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `TargetObjectName`         | **Yes**  | Exact `GameObject` name to match (e.g. `"menu_base(Clone)"`).                                                                                                                                                                                                                                                                                                         |
| `TargetPath`               | No       | Hierarchy path suffix to disambiguate objects with the same name. Forward-slash notation, matched from the object upward. E.g. `"Canvas/aspect_parent/menu_base(Clone)"`.                                                                                                                                                                                             |
| `SceneName`                | No       | Only apply this rule while this scene is active. Omit to apply in every scene. Case-insensitive.                                                                                                                                                                                                                                                                      |
| `Position`                 | No       | Sets `transform.localPosition`. Provide `x`, `y`, `z` as floats.                                                                                                                                                                                                                                                                                                      |
| `Rotation`                 | No       | Sets `transform.localEulerAngles` (Euler angles in degrees). Provide `x`, `y`, `z`.                                                                                                                                                                                                                                                                                   |
| `Scale`                    | No       | Sets `transform.localScale`. Provide `x`, `y`, `z`.                                                                                                                                                                                                                                                                                                                   |
| `Size`                     | No       | Sets absolute width and height on `UnityEngine.RectTransform` component (if present) via `SetSizeWithCurrentAnchors`. Provide `x` (width) and `y` (height) floats.                                                                                                                                                                                                    |
| `SetActive`                | No       | Calls `gameObject.SetActive(value)`. Use `true` or `false`.                                                                                                                                                                                                                                                                                                           |
| `TextAlignment`            | No       | Sets `Text.alignment` on the `UnityEngine.UI.Text` component (if present). See [Text Alignment Values](#text-alignment-values).                                                                                                                                                                                                                                       |
| `ChildAlignment`           | No       | Sets `LayoutGroup.childAlignment` on the `UnityEngine.UI.LayoutGroup` component (if present, e.g. horizontal/vertical/grid layouts). See [Text Alignment Values](#text-alignment-values).                                                                                                                                                                             |
| `FontSize`                 | No       | Sets `Text.fontSize` on the `UnityEngine.UI.Text` component (if present). Provide an integer.                                                                                                                                                                                                                                                                         |
| `ResizeTextForBestFit`     | No       | Sets `Text.resizeTextForBestFit`. Use `true` or `false`.                                                                                                                                                                                                                                                                                                              |
| `ResizeTextMaxSize`        | No       | Sets `Text.resizeTextMaxSize`. Provide an integer.                                                                                                                                                                                                                                                                                                                    |
| `ResizeTextMinSize`        | No       | Sets `Text.resizeTextMinSize`. Provide an integer.                                                                                                                                                                                                                                                                                                                    |
| `TextColorWhite`           | No       | Legacy shortcut to force `Text.color` to white. Use `Color` for custom colors.                                                                                                                                                                                                                                                                                        |
| `Color`                    | No       | Forces `Graphic.color` on `UnityEngine.UI.Graphic` components (`Text`, `Image`, `RawImage`). Re-enforced on every color write to prevent game overrides. Accepts Hex string (e.g. `"#FF5500"`, `"#FF5500FF"`), color name, or RGBA object (`{"r": 1.0, "g": 0.5, "b": 0.0, "a": 1.0}`). See [Supported Color Names](#supported-color-names) for a list of valid names. |
| `DisableShadow`            | No       | Disables all `UnityEngine.UI.Shadow` components on the matching GameObject. Use `true`.                                                                                                                                                                                                                                                                               |
| `DisableMask`              | No       | Disables all `UnityEngine.UI.Mask` and `UnityEngine.UI.RectMask2D` components on the matching GameObject. Use `true`.                                                                                                                                                                                                                                                 |
| `IgnoreLayout`             | No       | Adds/sets a `UnityEngine.UI.LayoutElement` with `ignoreLayout = true` to prevent parent `LayoutGroups` from overriding this object's position. Use `true`.                                                                                                                                                                                                            |
| `DisableContentSizeFitter` | No       | Disables all `UnityEngine.UI.ContentSizeFitter` components on the matching GameObject. Use `true`.                                                                                                                                                                                                                                                                    |
| `DisableLayoutGroup`       | No       | Disables all `UnityEngine.UI.LayoutGroup` components on the matching GameObject. Use `true`.                                                                                                                                                                                                                                                                          |
| `DisableLayoutElement`     | No       | Disables all `UnityEngine.UI.LayoutElement` components on the matching GameObject. Use `true`.                                                                                                                                                                                                                                                                        |
| `SiblingIndex`             | No       | Sets the sibling layout order/depth index in the hierarchy (e.g. `0` to move the object to the very back, or `-1` to bring it to the very front). Provide an integer.                                                                                                                                                                                                  |
| `NewImages`                | No       | A list of custom image UI elements to instantiate and parent under this GameObject. See [Inserting Custom Image Objects](#inserting-custom-image-objects-newimages) below.                                                                                                                                                                                              |

> **Note:** All fields except `TargetObjectName` are optional. Only include the ones you want to change — unspecified fields leave the object unchanged.

## Supported Color Names

When using a string for the `Color` field, you can use standard color names or the game's built-in UI text color presets:

### Standard Colors

- `white`, `black`, `red`, `green`, `blue`, `yellow`, `cyan`, `magenta`, `gray` (or `grey`), `clear`
- `navy` (`#000080`), `crimson` (`#DC143C`), `violet` (`#EE82EE`), `orange` (`#FFA500`)

### Native Game Colors

These map directly to the game's built-in `Last.UI.TextColors` palette:

- `resuscitationyellow`
- `keyhelpblack`
- `timestampblue`
- `lightblue`
- `game_white` (or `gamewhite`)
- `game_black` (or `gameblack`)
- `game_yellow` (or `gameyellow`)
- `game_blue` (or `gameblue`)
- `game_gray` (or `game_grey` / `gamegray` / `gamegrey`)
- `game_red` (or `gamered`)
- `game_green` (or `gamegreen`)

## When Rules Are Applied

Rules fire at two moments:

1. **Scene load** — when a scene finishes loading, all GameObjects in the scene are scanned and matching rules are applied.
2. **SetActive(true)** — when any GameObject is enabled at runtime, matching rules are applied immediately.

## Using `TargetPath` to Avoid Wrong Matches

If multiple objects share the same name (common in FFPR), add `TargetPath` to target only the one you want:

```json
{
  "TargetObjectName": "menu_base(Clone)",
  "TargetPath": "RootObject/Canvas/aspect_parent/menu_parent/menu_base(Clone)",
  "Scale": { "x": 0.9, "y": 0.9, "z": 1.0 }
}
```

The path is matched by walking up the transform hierarchy, so it does not need to start from the scene root — a suffix is enough.

> **Important:** Two common mistakes to avoid:
>
> - The **last segment of `TargetPath` must match `TargetObjectName`** exactly. The matcher walks upward from the object itself.
> - **No trailing slash.** A path ending with `/` produces an empty final segment that will never match, causing the rule to silently do nothing.
> - **Index-based sibling targeting (`Name[index]`)**: If multiple objects have the exact same name under the same parent, you can append a 0-based index to any path segment, e.g. `TargetPath: "parent_object/child_object[1]"`. The index is computed specifically among siblings that share that name (e.g., `[0]` is the first sibling with that name, `[1]` is the second sibling with that name, etc.).

## Disabling a Mask on a Specific Object

If you want to disable a mask on a specific element that might share a generic name with others (like `viewport` or `Mask`) under the same parent, combine `TargetPath` with an index and `DisableMask`:

```json
{
  "TargetObjectName": "viewport",
  "TargetPath": "Canvas/aspect_parent/menu_parent/scroll_view/viewport[0]",
  "DisableMask": true
}
```

## Hiding an Object

```json
{
  "TargetObjectName": "some_ui_element",
  "SceneName": "MainMenu",
  "SetActive": false
}
```

> **Note on `SetActive: false` behaviour:** The rule uses a Harmony prefix that intercepts every `SetActive(true)` call and flips it to `false` before Unity processes it. This permanently prevents the object from becoming active — no flicker, no one-frame delay.

## Inserting Custom Image Objects (`NewImages`)

You can instantiate and insert new custom image objects (with standard Unity UI `Image` components) as children of a targeted UI element using the `NewImages` property.

The image file path is resolved **relative to the `ObjectConfig.json` file** itself. If `Size` is omitted, the image will default to its natural pixel dimensions.

> [!TIP]
> **Sidecar Metadata Support**: Just like standard texture overrides, you can drop a sidecar `.json` metadata file next to your custom image (e.g., `my_images/badge.json` next to `my_images/badge.png`) to define custom **9-slicing borders**, **pivots**, **pixelsPerUnit**, filter modes, and texture sub-rects.

```json
{
  "TargetObjectName": "menu_base(Clone)",
  "NewImages": [
    {
      "Name": "custom_badge",
      "ImagePath": "my_images/badge.png",
      "Position": { "x": 120, "y": -45, "z": 0 },
      "Size": { "x": 64, "y": 64 },
      "Color": "#FFFFFF"
    }
  ]
}
```

### Fields inside `NewImages`

| Field                      | Required | Description                                                                                                                                                                                                                                                                                         |
| -------------------------- | -------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `Name`                     | **Yes**  | The name of the new child GameObject to create. If an object with this name already exists as a child, it will be updated/re-used rather than duplicated. **Supports path-like names** (e.g., `"container_name/image_name"`) to automatically create intermediate empty container GameObjects. |
| `ImagePath`                | **Yes**  | Path to the image file (supporting `.png`, `.jpg`, `.jpeg`, `.tga`, or `.dds`), relative to the directory of the `ObjectConfig.json`.                                                                                                                                                              |
| `Position`                 | No       | Sibling-local position offset (`x`, `y`, `z`).                                                                                                                                                                                                                                                     |
| `Rotation`                 | No       | Euler rotation angles (`x`, `y`, `z`).                                                                                                                                                                                                                                                             |
| `Scale`                    | No       | Sibling-local scale factors (`x`, `y`, `z`). Defaults to `1.0` if omitted.                                                                                                                                                                                                                         |
| `Size`                     | No       | Width (`x`) and height (`y`) bounds. Defaults to the image's natural dimensions if omitted.                                                                                                                                                                                                         |
| `Color`                    | No       | Color tint overlay to apply to the image component. Supports Hex strings or RGBA objects.                                                                                                                                                                                                           |
| `ImageType`                | No       | Sets the render type for the Unity UI Image component. Accepted values (case-insensitive): `Simple`, `Sliced`, `Tiled`, `Filled`. Defaults to `Sliced` if a border is present, or `Simple` if not.                                                                                                  |
| `SiblingIndex`             | No       | Sets the sibling draw/layout depth order of the new image (e.g., `0` to place it at the very back, or `-1` to place it at the very front).                                                                                                                                                          |
| `IgnoreLayout`             | No       | Adds/sets a `UnityEngine.UI.LayoutElement` with `ignoreLayout = true` on the new image. Use `true`.                                                                                                                                                                                                 |
| `DisableContentSizeFitter` | No       | Disables any `UnityEngine.UI.ContentSizeFitter` component on the new image object. Use `true`.                                                                                                                                                                                                      |
| `DisableLayoutGroup`       | No       | Disables any `UnityEngine.UI.LayoutGroup` component on the new image object. Use `true`.                                                                                                                                                                                                            |
| `DisableLayoutElement`     | No       | Disables any `UnityEngine.UI.LayoutElement` component on the new image object. Use `true`.                                                                                                                                                                                                          |

## Text Alignment Values

| Value          | Description                        |
| -------------- | ---------------------------------- |
| `UpperLeft`    | Top-left corner                    |
| `UpperCenter`  | Top-center                         |
| `UpperRight`   | Top-right corner                   |
| `MiddleLeft`   | Vertically centered, left-aligned  |
| `MiddleCenter` | Fully centered                     |
| `MiddleRight`  | Vertically centered, right-aligned |
| `LowerLeft`    | Bottom-left corner                 |
| `LowerCenter`  | Bottom-center                      |
| `LowerRight`   | Bottom-right corner                |

Values are case-insensitive. If the object has no corresponding component (`Text` for `TextAlignment`, or `LayoutGroup` for `ChildAlignment`), or the value is unrecognized, a warning is written to the log and the field is skipped.

## Scaled-Down Menu

`UI.ScaledDownMenu` (default `true`) — Shrinks the in-game menu by 10% by setting `localScale` to `(0.9, 0.9, 1.0)` on:

- `Canvas/aspect_parent/menu_parent/menu_base(Clone)`
- `RootObject/sab_canvas/root/ui_root`

## Save Highlight Color

`UI.SaveHighlightColor` (default `Disable`) — Overrides the Quick Save and Auto Save slot highlight color.

- **Options**: `Original` (game default), `DarkNavy`, `DarkGreen`, `DarkViolet`, `DarkYellow`, `DarkOrange`, `Disable`.
- **Disable Aliases**: You can also use `Disabled`, `Off`, or `None` to disable the highlight slot entirely.
- **Fallback Behavior**: If an unrecognized value is set, the color defaults to `DarkNavy` to ensure deterministic rendering.

## Title Screen & Main Menu Background Images

### Title Screen Background Color

`UI.TitleScreenBgColor` — Controls the color of the title screen's solid background panel.

Options: `original` (game default), `white`, `black`, `navy`, `crimson`, `violet`.

The patch intercepts the `Graphic.color` setter and re-enforces the chosen color on every material update to prevent the game from overriding it.

### Title Screen Full Background Image

Drop any supported image named `TitlescreenFullBG` into any mod folder to inject a custom full-screen background image on the title screen. No config entry is required — if the file is absent, nothing happens.

```
<GameRoot>/Modules/00-Mods/MyMod/TitlescreenFullBG.png
```

**Supported formats:** `png`, `jpg`, `jpeg`, `tga`, `dds`

**How it works:**

The patch watches for the title screen's internal `background` object at:

```
background_canvas/ui_root/backgrou_root/background
```

When that object activates, a new `fullbg` `RawImage` GameObject is injected as a sibling immediately above it, stretched to fill the parent rect:

```
background_canvas/ui_root/backgrou_root/
  ├── background   ← original solid-color background (still tinted by TitleScreenBgColor)
  └── fullbg       ← injected — renders on top, covers background
```

**Notes:**

- The object is only created once per activation cycle — no duplicates on re-activation.
- For best results, use an image sized to your target resolution (e.g. 1920×1080).

#### Custom Title Logo Image Overrides

When using custom full-screen background images, you may want to hide or override the game's built-in title logos. To do this, replace the following three texture files with completely transparent PNG files in your mod folder:
- `TitleLogoImage`
- `TitleLogoImage_EN`
- `TitleLogoImage_ZH-CH`

> [!NOTE]
> The game's main title logos are tied directly to the fade-in animation timeline sequence on startup, making them extremely difficult to cleanly patch via Harmony. Replacing these files with transparent textures on disk is the recommended way to hide or override them.

### Main Menu Background Image

Drop any supported image named `MainMenuBg` into any mod folder to inject a custom background image behind the main menu. No config entry is required — if the file is absent, nothing happens.

```
<GameRoot>/Modules/00-Mods/MyMod/MainMenuBg.png
```

**Supported formats:** `png`, `jpg`, `jpeg`, `tga`, `dds`

**How it works:**

The patch watches for the main menu's `menu_parent` container or `menu_base(Clone)` object under:

```
Canvas/aspect_parent/menu_parent
```

When either is activated, a new `MainMenuBgObject` `RawImage` GameObject is injected as a sibling of `menu_parent` immediately behind it (lower sibling index), stretched to fill the parent `aspect_parent` rect. The background automatically mirrors the active state of `menu_parent` and is cleaned up when `menu_parent` is destroyed.
