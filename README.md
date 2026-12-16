# KupoUI.PR

A BepInEx IL2CPP plugin for the Final Fantasy Pixel Remaster series (FF1–FF6) that provides runtime UI patches, custom texture replacement, dialogue enhancements, and data-driven GameObject tweaks.

### Background & Origins

KupoUI.PR grew out of the development of the new version of _Darker UI_. It was originally designed to resolve major stress points in FFPR UI development. Because of the way the game handles assets, making UI mods for the Pixel Remasters has historically been tedious and required editing dozens of redundant files.

After spending time modding another game and learning new approaches, I applied those lessons here. What began as a simple tool to address specific UI pain points quickly expanded into a much larger framework. Eventually, I decided to separate it into a standalone BepInEx plugin. Its name, KupoUI.PR, is a nod to the classic Kupo UI mod for Final Fantasy IX.

This framework is not intended to replace Magicite, Memoria, or FFPRFix. While there is some functional overlap, each tool serves a different purpose and should be used in tandem.

### Incompatibilities

- **Memoria's Classic Text Box Framework**: Not recommended. Both frameworks modify the text box UI, but they use fundamentally different methods that will conflict.
- **Speaker Portrait Mods**: Any mod that alters the structure of the dialogue message box to insert portraits may conflict with the built-in speaker portrait injector.

---

## 📚 Documentation

| Doc | Description |
|-----|-------------|
| [Changelog](CHANGELOG.md) | Release history and recent updates |
| [Configuration Reference](docs/configuration-reference.md) | Full config key table for `faospark.kupoui.pr.cfg` |
| [1. 🎨 Texture & Theme Engine](docs/01-texture-theme-engine.md) | Folder layout, lookup priority, path-based overrides, sidecar metadata, battle backgrounds, hot-reload |
| [2. 📐 GameObject & Layout Engine](docs/02-gameobject-layout-engine.md) | `ObjectConfig.json` full reference — move, scale, recolor, hide, insert images |
| [3. 💬 Dialogue & Portrait Engine](docs/03-dialogue-portrait-engine.md) | Speaker names, portraits, menu portrait remapper, `SpeakerNames.json` |
| [4. 🔤 Font & Typography Engine](docs/04-font-typography-engine.md) | `fontconfig.json` — custom font swap, line spacing, language scoping |
| [5. 📝 Text & Inline Icon Engine](docs/05-text-icon-engine.md) | `TextConfig.json`, `IconsConfig.json`, atlas caching, language-agnostic icons |
| [6. 🛠️ Logging & Utility Engine](docs/06-logging-utility-engine.md) | Mod loader, texture conflict detection, diagnostics, utility settings |

---

## Core Engine Architecture

KupoUI.PR is structured as a suite of **6 Core Engines**:

### 1. 🎨 Texture & Theme Engine
- **5-Layer Priority Pipeline**: Swap UI themes, frames, bg colors, cursors, & button prompts cleanly.
- **Prefabs, Materials & Battle Backgrounds**: Replace static, multi-layer, animated, shader-material (including secondary texture slots like `_AnimTex` and gradient maps), and sprite-switcher battle backgrounds without bundle editing, with automatic UV wrap-mode preservation for scrolling BGs.
- **Sidecar Metadata**: Fine-tune 9-slice borders, UV wrap modes (auto-tiling), scale, & PPU per image.
- **Hot-Reload**: Live texture updates on disk save without restarting the game.

### 2. 📐 GameObject & Layout Engine (`ObjectConfig.json`)
- **Runtime UI Manipulation**: Move, rotate, scale, hide, or recolor any UI element in the game.
- **Targeted Hierarchy Pathing**: Disambiguate duplicate UI elements via paths & sibling indexes.
- **Custom Image Insertion**: Drop new UI images (`NewImages`) into existing screens without writing C#.
- **Layout Tweaks & Backgrounds**: Scaled-down in-game menu (10% shrink), custom save slot highlight colors, & full-screen title/main menu background images (`TitlescreenFullBG`, `MainMenuBg`).

### 3. 💬 Dialogue & Portrait Engine
- **Dynamic Portrait Injection**: Inject speaker portraits into speech boxes with custom padding & offsets.
- **Speaker Formatting**: Auto-prepend speaker names, UPPERCASE mode, line breaks, & word wrapping.
- **Menu Portrait Remapper**: Custom portraits for FF2, FF4, & FF6 with aspect ratio preservation.

### 4. 🔤 Font & Typography Engine (`fontconfig.json`)
- **Custom Font Swap**: Use system-wide fonts (installed for all users) per language & UI role (`Main`, `Title`, `Battle`, `Number`).
- **Typography Tuning**: Custom font scaling, line spacing, vertical offsets, & dialogue font size lock.

### 5. 📝 Text & Inline Icon Engine (`TextConfig.json` & `IconsConfig.json`)
- **Data-Driven Text Overrides**: Swap text by key, exact string match, or Regex search-and-replace.
- **Rich Text Inline Icons**: Inject custom icon tags (`<IC_BAG>`) into text & items across all languages.
- **Atlas Disk Caching & Full Color**: Auto-packs icons into atlases, caches on disk, & option to disable item dimming.

### 6. 🛠️ Logging & Utility Engine
- **Utility Settings**: Disable mouse cursor, force VSync, DDS textures, & texture hot-reload.
- **Mod Discovery & Conflict Detection**: Scans active mods in `00-Mods/` & alerts on texture conflicts.
- **Developer Diagnostics**: Dedicated loggers to trace textures, battle sprites, fonts, dialogue keys, inline icons, & UI logic.

---

## Build Requirements

1. Install BepInEx IL2CPP (6.0-pre.2 or newer) into your FFPR game folder.
2. Ensure interop assemblies are generated (`BepInEx/interop`).
3. Build with `BepInExDir` pointing to that game's BepInEx folder.

```powershell
# Release build
dotnet build .\KupoUI.PR.csproj -c Release

# Debug build
dotnet build .\KupoUI.PR.csproj -c Debug
```

| IMPORTANT ! : This is just the repo for the DLL of KupoUI.PR . if you want to Experience Darker UI . You need to download the appropriate version from Nexus mods

---

## Install

Copy the output DLL from:

```
bin/Release/net472/KupoUI.PR.dll
```

to:

```
BepInEx/plugins/
```

### Linux & Steam Deck Compatibility

Since BepInEx uses a custom `winhttp.dll` to inject itself into the game, Proton will ignore it by default on Linux and Steam Deck. You must force Proton to load the local version:

1. Right-click the game in your Steam Library and select **Properties...**.
2. In the **General** tab, scroll down to the **Launch Options** section.
3. Paste the following line:
   ```bash
   export WINEDLLOVERRIDES="winhttp=n,b"; %command%
   ```
