# Changelog

All notable changes to **KupoUI.PR** are documented in this file.

## v2026.2 — 2026-12-16

### Battle Background, Effect & Material Replacement (FF1–FF6 PR)
- **Material & Secondary Shader Texture Slots:** Extended [AssetAddressTracker.cs](src/Textures/AssetAddressTracker.cs) to inspect `sharedMaterials` on all `Renderer` components (including `SpriteRenderer`s with custom materials, `MeshRenderer`s, and `ParticleSystemRenderer`s) via `Material.GetTexturePropertyNameIDs()`. Both `_MainTex` and secondary shader texture slots (such as `BG_FF5_*_Animtex`, `gradationmap1`/`gradationmap2`, and `BG_FF4_23` / `BG_FF5_31` materials) are now tracked and replaceable.
- **Battle VFX (`Battle/Effect`) Prefab Support:** Extended the prefab sprite, shader material slot, and sprite/texture array replacement pipeline to `Battle/Effect` prefabs (spells, summons, particle effects, weapon trails, and status VFX).
- **Sprite & Texture Array Support (`BackgroundSpriteSwitcher`):** Updated `AssetAddressTracker.ScanComponentProperties` to scan and replace `Sprite`, `Texture`, and `Texture2D` arrays/lists on background and effect components, covering `BackgroundSpriteSwitcher.switchSprites` in FF5 and FF6 while remaining fully compatible with FF1–FF4.
- **Runtime Battle Background Effect Hooks:** Added Harmony prefixes on `BattleBackgroundController.SetMaterialTexture` and `BattleBackgroundController.SetMultiSprite` in [CustomTexturePatch.cs](src/Patches/CustomTexturePatch.cs) to intercept runtime material texture updates and multi-sprite battle effect overlays without interfering with `RenderTexture`s.
- **Automatic Wrap-Mode Preservation:** Added `TextureResolver.TryCreateReplacementTexture` and optional `preserveWrapMode` support in [TextureResolver.cs](src/Textures/TextureResolver.cs) so scrolling and tiling battle backgrounds automatically preserve their original `wrapModeU`/`wrapModeV` (`Repeat`, `Mirror`, etc.) unless explicitly overridden in sidecar `.json` metadata.

### Stability & Lifecycle
- **IL2CPP Pointer Liveness & Scene-Load Cache Pruning:** Paired tracked native `IntPtr` addresses in [AssetAddressTracker.cs](src/Textures/AssetAddressTracker.cs) with `UnityEngine.Object` liveness handles so recycled pointers from unloaded scenes never match stale asset addresses, and added a `SceneManager.Internal_SceneLoaded` cleanup hook to prune dead cache entries and reset per-scene miss-caches without affecting `DontDestroyOnLoad` UI assets.
- **Plugin Version Sync:** Updated `PluginVersion` in [KupoUIPRPlugin.cs](src/KupoUIPRPlugin.cs) to `2026.2.0` so BepInEx logs accurately reflect the installed release.

### Dialogue & UI Fixes
- **Improved `HideSpeakerTag` Reliability:** Refactored [HideSpeakerTagPatch.cs](src/Patches/HideSpeakerTagPatch.cs) to hook `MessageWindowController.SetEnableSpeker` and `MessageWindowController.SetSpekerAnchor` directly (moving `spekerBase` off-screen with zero scale), ensuring speaker name tags stay hidden across reparenting (`spekerLeftParent`/`spekerRightParent`) and non-upper anchors (lower/middle/opera).

### Documentation & Build
- Split feature documentation into modular guides under [docs/](docs/) and documented multi-layer, animated, and shader battle background support in [docs/01-texture-theme-engine.md](docs/01-texture-theme-engine.md).
- Updated [Directory.Build.props](Directory.Build.props) to respect explicit `-p:BepInExDir=...` overrides.

---

## v2026.1 — 2026-09-11

- Initial public release of **KupoUI.PR** with all 6 Core Engines:
  1. Texture & Theme Engine (5-layer priority pipeline, prefabs/Addressables, sidecar metadata, hot-reload)
  2. GameObject & Layout Engine (`ObjectConfig.json`)
  3. Dialogue & Portrait Engine (`SpeakerNames.json`, speaker portraits, menu portrait remapper)
  4. Font & Typography Engine (`fontconfig.json`)
  5. Text & Inline Icon Engine (`TextConfig.json`, `IconsConfig.json`, atlas caching)
  6. Logging & Utility Engine (mod conflict detection, DDS textures, VSync, diagnostics)
