using System;
using System.Collections.Generic;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Last.Management;
using UnityEngine;
using UnityEngine.UI;

namespace KupoUI.PR.Textures;

/// <summary>
/// Tracks Unity addressable asset addresses by their IL2CPP native pointer.
/// Hooks ResourceManager.IsLoadAssetCompleted to record which address each
/// loaded sprite/texture object was loaded from. This enables path-based
/// texture resolution for assets under the GameAssets hierarchy, preventing
/// filename collisions across different bundles.
/// </summary>
[HarmonyPatch(typeof(ResourceManager), nameof(ResourceManager.IsLoadAssetCompleted))]
internal static class AssetAddressTracker
{
    // Maps IL2CPP native object pointer → (addressable asset address, UnityEngine.Object liveness handle).
    // Checking Target == null detects Unity-destroyed assets so recycled native pointers
    // never inherit a stale asset address from an unloaded scene or Addressable.
    private static readonly Dictionary<IntPtr, (string Address, UnityEngine.Object Target, bool HasUnityTarget)> AddressByPointer =
        new Dictionary<IntPtr, (string Address, UnityEngine.Object Target, bool HasUnityTarget)>();

    /// <summary>
    /// Attempts to retrieve the addressable asset address for a given IL2CPP native pointer.
    /// </summary>
    internal static bool TryGetAddress(IntPtr nativePointer, out string assetAddress)
    {
        if (nativePointer == IntPtr.Zero)
        {
            assetAddress = null;
            return false;
        }

        if (AddressByPointer.TryGetValue(nativePointer, out var entry))
        {
            if (entry.HasUnityTarget && entry.Target == null)
            {
                AddressByPointer.Remove(nativePointer);
                assetAddress = null;
                return false;
            }

            assetAddress = entry.Address;
            return true;
        }

        assetAddress = null;
        return false;
    }

    /// <summary>
    /// Removes entries whose underlying native UnityEngine.Object has been destroyed/unloaded.
    /// Safe to call on scene transitions without disturbing persistent DontDestroyOnLoad UI assets.
    /// </summary>
    internal static int PruneDeadEntries()
    {
        if (AddressByPointer.Count == 0)
        {
            return 0;
        }

        List<IntPtr> deadKeys = null;
        foreach (var kvp in AddressByPointer)
        {
            if (kvp.Value.HasUnityTarget && kvp.Value.Target == null)
            {
                deadKeys ??= new List<IntPtr>();
                deadKeys.Add(kvp.Key);
            }
        }

        if (deadKeys == null)
        {
            return 0;
        }

        for (int i = 0; i < deadKeys.Count; i++)
        {
            AddressByPointer.Remove(deadKeys[i]);
        }

        return deadKeys.Count;
    }

    internal static bool TryGetAddress(Sprite sprite, Texture2D texture, out string assetAddress)
    {
        assetAddress = null;

        if (sprite != null && TryGetAddress(sprite.Pointer, out assetAddress))
        {
            return true;
        }

        if (texture != null && TryGetAddress(texture.Pointer, out assetAddress))
        {
            return true;
        }

        return false;
    }

    [HarmonyPostfix]
    // Harmony injects: addressName = original param, __result = return value
    private static void Postfix(string addressName, bool __result)
    {
        if (!__result || string.IsNullOrEmpty(addressName))
        {
            return;
        }

        // Only track GameAssets entries; everything else is irrelevant for path-based
        // resolution and we want to keep the dictionary small.
        if (addressName.IndexOf("GameAssets", StringComparison.OrdinalIgnoreCase) < 0)
        {
            return;
        }

        try
        {
            var instance = ResourceManager.Instance;
            if (instance == null)
            {
                return;
            }

            var dic = instance.completeAssetDic;
            if (dic == null)
            {
                if (KupoUIPRPlugin.IsTextureLoggerEnabled)
                {
                    KupoUIPRPlugin.PluginLog.LogWarning($"[AssetAddressTracker] completeAssetDic is null");
                }
                return;
            }

            if (!dic.ContainsKey(addressName))
            {
                if (KupoUIPRPlugin.IsTextureLoggerEnabled)
                {
                    KupoUIPRPlugin.PluginLog.LogWarning($"[AssetAddressTracker] completeAssetDic does not contain key: {addressName}");
                }
                return;
            }

            var asset = dic[addressName];
            if (asset == null)
            {
                if (KupoUIPRPlugin.IsTextureLoggerEnabled)
                {
                    KupoUIPRPlugin.PluginLog.LogWarning($"[AssetAddressTracker] asset is null in completeAssetDic for: {addressName}");
                }
                return;
            }

            var unityAsset = asset.TryCast<UnityEngine.Object>();
            AddressByPointer[asset.Pointer] = (addressName, unityAsset, unityAsset != null);

            var sprite = asset.TryCast<Sprite>();
            var texture2d = asset.TryCast<Texture2D>();
            var go = asset.TryCast<GameObject>();

            // UI code can receive cloned Sprite instances later, but they usually still point
            // at the original texture. Index the texture pointer as well so path-based
            // resolution survives sprite cloning/instantiation.
            if (sprite != null && sprite.texture != null)
            {
                AddressByPointer[sprite.texture.Pointer] = (addressName, sprite.texture, true);
            }

            if (KupoUIPRPlugin.EnableCustomTextures && texture2d != null)
            {
                if (!(TextureResolver.IsLikelyAtlasTextureName(texture2d.name)
                    && !TextureResolver.HasTextureOverride(texture2d.name)
                    && !TextureResolver.HasPathOverride(addressName)))
                {
                    TextureResolver.TryReplaceTextureInPlace(texture2d, texture2d.name, addressName);
                }
            }

            if (go != null)
            {
                bool isBattleAssetPrefab =
                    addressName.IndexOf("Background", StringComparison.OrdinalIgnoreCase) >= 0
                    || addressName.IndexOf("Battle/Effect", StringComparison.OrdinalIgnoreCase) >= 0
                    || addressName.IndexOf("Battle\\Effect", StringComparison.OrdinalIgnoreCase) >= 0;
                var components = go.GetComponentsInChildren<Component>(true);
                if (components != null)
                {
                    foreach (var comp in components)
                    {
                        if (comp == null) continue;

                        var sr = comp.TryCast<SpriteRenderer>();
                        var img = comp.TryCast<Image>();
                        var rawImg = comp.TryCast<RawImage>();
                        var r = comp.TryCast<Renderer>();

                        if (sr != null)
                        {
                            var spriteSubAddress = RegisterSprite(sr.sprite, addressName);
                            if (KupoUIPRPlugin.EnableCustomTextures && isBattleAssetPrefab && sr.sprite != null && !sr.sprite.name.EndsWith("_Custom", StringComparison.OrdinalIgnoreCase))
                            {
                                if (TextureResolver.TryCreateReplacementSprite(sr.sprite, out var replacement, spriteSubAddress ?? addressName, preserveWrapMode: true))
                                {
                                    sr.sprite = replacement;
                                }
                            }
                        }

                        if (r != null)
                        {
                            ProcessRendererMaterials(r, addressName, isBattleAssetPrefab);
                        }
                        else if (img != null)
                        {
                            RegisterSprite(img.sprite, addressName);
                        }
                        else if (rawImg != null)
                        {
                            RegisterTexture(rawImg.texture, addressName);
                        }
                        else
                        {
                            ScanComponentProperties(comp, addressName, isBattleAssetPrefab);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            if (KupoUIPRPlugin.IsTextureLoggerEnabled)
            {
                KupoUIPRPlugin.PluginLog.LogError($"[AssetAddressTracker] Error in Postfix: {ex.Message}");
            }
        }
    }

    private static void ProcessRendererMaterials(Renderer renderer, string addressName, bool replaceBackgroundTextures)
    {
        var sharedMats = renderer.sharedMaterials;
        if (sharedMats == null)
        {
            return;
        }

        foreach (var mat in sharedMats)
        {
            if (mat == null)
            {
                continue;
            }

            bool processedAnySlot = false;
            try
            {
                var propIds = mat.GetTexturePropertyNameIDs();
                if (propIds != null && propIds.Length > 0)
                {
                    for (int i = 0; i < propIds.Length; i++)
                    {
                        int propId = propIds[i];
                        var tex = mat.GetTexture(propId);
                        if (tex == null)
                        {
                            continue;
                        }

                        processedAnySlot = true;
                        var subAddress = RegisterTexture(tex, addressName);

                        if (KupoUIPRPlugin.EnableCustomTextures && replaceBackgroundTextures)
                        {
                            var tex2d = tex.TryCast<Texture2D>();
                            if (tex2d != null && !tex2d.name.EndsWith("_Custom", StringComparison.OrdinalIgnoreCase))
                            {
                                if (TextureResolver.TryCreateReplacementTexture(tex2d, out var replacement, subAddress ?? addressName, preserveWrapMode: true))
                                {
                                    mat.SetTexture(propId, replacement);
                                }
                            }
                        }
                    }
                }
            }
            catch
            {
                // Fall back to mainTexture below if shader property enumeration fails
            }

            if (!processedAnySlot && mat.mainTexture != null)
            {
                var subAddress = RegisterTexture(mat.mainTexture, addressName);
                if (KupoUIPRPlugin.EnableCustomTextures && replaceBackgroundTextures)
                {
                    var tex2d = mat.mainTexture.TryCast<Texture2D>();
                    if (tex2d != null && !tex2d.name.EndsWith("_Custom", StringComparison.OrdinalIgnoreCase))
                    {
                        if (TextureResolver.TryCreateReplacementTexture(tex2d, out var replacement, subAddress ?? addressName, preserveWrapMode: true))
                        {
                            mat.mainTexture = replacement;
                        }
                    }
                }
            }
        }
    }

    private static string RegisterSprite(Sprite sprite, string addressName)
    {
        if (sprite == null)
        {
            return null;
        }

        var name = TextureResolver.NormalizeName(sprite.name);
        if (string.IsNullOrEmpty(name))
        {
            return null;
        }

        var subAddress = GetSubAddress(addressName, name);
        AddressByPointer[sprite.Pointer] = (subAddress, sprite, true);

        // [OPT-PERF] Invalidate miss-caches: the sprite now has a known address so a
        // subsequent override attempt should re-run the full lookup rather than short-circuit.
        var spriteId = sprite.GetInstanceID();
        TextureResolver.RemoveSpriteFromSkippedCache(spriteId);
        KupoUI.PR.Patches.CustomTexturePatch.RemoveFromCaches(spriteId);

        if (sprite.texture != null)
        {
            RegisterTexture(sprite.texture, addressName);
        }

        return subAddress;
    }

    private static string RegisterTexture(Texture texture, string addressName)
    {
        if (texture == null)
        {
            return null;
        }

        var name = TextureResolver.NormalizeName(texture.name);
        if (string.IsNullOrEmpty(name))
        {
            return null;
        }

        var subAddress = GetSubAddress(addressName, name);
        AddressByPointer[texture.Pointer] = (subAddress, texture, true);

        // [OPT-PERF] Invalidate texture miss-cache so the new address is used on next lookup.
        TextureResolver.RemoveTextureFromSkippedCache(texture.GetInstanceID());
        return subAddress;
    }

    private static string GetSubAddress(string addressName, string name)
    {
        if (string.IsNullOrEmpty(addressName))
        {
            return name;
        }

        var path = addressName.Replace('\\', '/');
        var lastSlash = path.LastIndexOf('/');
        if (lastSlash < 0)
        {
            return $"{path}/{name}";
        }

        var prefabFileNameWithExt = path.Substring(lastSlash + 1);
        var prefabFileName = prefabFileNameWithExt;
        var extDot = prefabFileNameWithExt.LastIndexOf('.');
        if (extDot > 0)
        {
            prefabFileName = prefabFileNameWithExt.Substring(0, extDot);
        }

        var parentPath = path.Substring(0, lastSlash);
        var secondLastSlash = parentPath.LastIndexOf('/');
        var parentDirName = secondLastSlash >= 0 ? parentPath.Substring(secondLastSlash + 1) : parentPath;

        // Case 1: Texture name matches containing directory name (e.g. BG_FF4_01 inside BG_FF4_01/BgPrefab.prefab)
        // Map it directly to [GrandparentPath]/[TextureName] (e.g. Assets/.../Background/BG_FF4_01)
        if (!string.IsNullOrEmpty(parentDirName) && string.Equals(name, parentDirName, StringComparison.OrdinalIgnoreCase))
        {
            var grandparentSlash = parentPath.LastIndexOf('/');
            if (grandparentSlash >= 0)
            {
                var grandparentPath = parentPath.Substring(0, grandparentSlash);
                return $"{grandparentPath}/{name}";
            }
        }

        // Case 2: Generic prefab filename (e.g. "BgPrefab"). Omit the generic segment to avoid redundant nesting.
        if (string.Equals(prefabFileName, "BgPrefab", StringComparison.OrdinalIgnoreCase))
        {
            return $"{parentPath}/{name}";
        }

        // Case 3: Standard composite path key
        return $"{parentPath}/{prefabFileName}/{name}";
    }

    private static void ScanComponentProperties(Component comp, string addressName, bool replaceBackgroundAssets)
    {
        try
        {
            var type = comp.GetType();
            // Only reflect on non-Unity assemblies to keep it fast
            var assemblyName = type.Assembly.GetName().Name;
            if (assemblyName.StartsWith("UnityEngine", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            var props = type.GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            foreach (var p in props)
            {
                try
                {
                    if (!p.CanRead) continue;
                    if (p.GetIndexParameters().Length > 0) continue;

                    var val = p.GetValue(comp, null);
                    if (val == null) continue;

                    if (val is Sprite sprite)
                    {
                        var subAddr = RegisterSprite(sprite, addressName);
                        if (replaceBackgroundAssets && KupoUIPRPlugin.EnableCustomTextures && p.CanWrite
                            && !sprite.name.EndsWith("_Custom", StringComparison.OrdinalIgnoreCase)
                            && TextureResolver.TryCreateReplacementSprite(sprite, out var rep, subAddr ?? addressName, preserveWrapMode: true))
                        {
                            p.SetValue(comp, rep, null);
                        }
                    }
                    else if (val is Texture texture)
                    {
                        var subAddr = RegisterTexture(texture, addressName);
                        if (replaceBackgroundAssets && KupoUIPRPlugin.EnableCustomTextures && p.CanWrite)
                        {
                            var tex2d = texture.TryCast<Texture2D>();
                            if (tex2d != null && !tex2d.name.EndsWith("_Custom", StringComparison.OrdinalIgnoreCase)
                                && TextureResolver.TryCreateReplacementTexture(tex2d, out var rep, subAddr ?? addressName, preserveWrapMode: true))
                            {
                                p.SetValue(comp, rep, null);
                            }
                        }
                    }
                    else if (val is Il2CppReferenceArray<Sprite> spriteArray)
                    {
                        for (int i = 0; i < spriteArray.Length; i++)
                        {
                            var item = spriteArray[i];
                            if (item == null) continue;
                            var subAddr = RegisterSprite(item, addressName);
                            if (replaceBackgroundAssets && KupoUIPRPlugin.EnableCustomTextures
                                && !item.name.EndsWith("_Custom", StringComparison.OrdinalIgnoreCase)
                                && TextureResolver.TryCreateReplacementSprite(item, out var rep, subAddr ?? addressName, preserveWrapMode: true))
                            {
                                spriteArray[i] = rep;
                            }
                        }
                    }
                    else if (val is Il2CppSystem.Collections.Generic.List<Sprite> spriteList)
                    {
                        for (int i = 0; i < spriteList.Count; i++)
                        {
                            var item = spriteList[i];
                            if (item == null) continue;
                            var subAddr = RegisterSprite(item, addressName);
                            if (replaceBackgroundAssets && KupoUIPRPlugin.EnableCustomTextures
                                && !item.name.EndsWith("_Custom", StringComparison.OrdinalIgnoreCase)
                                && TextureResolver.TryCreateReplacementSprite(item, out var rep, subAddr ?? addressName, preserveWrapMode: true))
                            {
                                spriteList[i] = rep;
                            }
                        }
                    }
                    else if (val is Il2CppReferenceArray<Texture> textureArray)
                    {
                        for (int i = 0; i < textureArray.Length; i++)
                        {
                            var item = textureArray[i];
                            if (item == null) continue;
                            var subAddr = RegisterTexture(item, addressName);
                            if (replaceBackgroundAssets && KupoUIPRPlugin.EnableCustomTextures)
                            {
                                var tex2d = item.TryCast<Texture2D>();
                                if (tex2d != null && !tex2d.name.EndsWith("_Custom", StringComparison.OrdinalIgnoreCase)
                                    && TextureResolver.TryCreateReplacementTexture(tex2d, out var rep, subAddr ?? addressName, preserveWrapMode: true))
                                {
                                    textureArray[i] = rep;
                                }
                            }
                        }
                    }
                    else if (val is Il2CppReferenceArray<Texture2D> texture2dArray)
                    {
                        for (int i = 0; i < texture2dArray.Length; i++)
                        {
                            var item = texture2dArray[i];
                            if (item == null) continue;
                            var subAddr = RegisterTexture(item, addressName);
                            if (replaceBackgroundAssets && KupoUIPRPlugin.EnableCustomTextures
                                && !item.name.EndsWith("_Custom", StringComparison.OrdinalIgnoreCase)
                                && TextureResolver.TryCreateReplacementTexture(item, out var rep, subAddr ?? addressName, preserveWrapMode: true))
                            {
                                texture2dArray[i] = rep;
                            }
                        }
                    }
                    else if (val is Il2CppSystem.Object il2CppObj)
                    {
                        var s = il2CppObj.TryCast<Sprite>();
                        if (s != null)
                        {
                            RegisterSprite(s, addressName);
                        }
                        else
                        {
                            var t = il2CppObj.TryCast<Texture>();
                            if (t != null)
                            {
                                RegisterTexture(t, addressName);
                            }
                        }
                    }
                }
                catch
                {
                    // Ignore property read errors
                }
            }
        }
        catch
        {
            // Ignore type reflection errors
        }
    }
}
