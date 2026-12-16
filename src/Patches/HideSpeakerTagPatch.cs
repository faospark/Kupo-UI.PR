using System;
using HarmonyLib;
using Last.Message;
using UnityEngine;

namespace KupoUI.PR.Patches;

/// <summary>
/// Hides speaker name tag bubbles when HideSpeakerTag config is enabled.
///
/// Covered targets:
///   - Normal message window: hooks MessageWindowController.SetEnableSpeker and
///     MessageWindowController.SetSpekerAnchor directly so reparenting into
///     spekerLeftParent/spekerRightParent (which resets localPosition to zero)
///     and non-upper window anchors (lower/middle/opera) are all handled reliably.
///   - Battle message window: GameObject.SetActive postfix on
///     …/battle_message_window(Clone)/message_root/left/speaker and right/speaker.
/// </summary>
[HarmonyPatch]
internal static class HideSpeakerTagPatch
{
    // Battle dialogue window — left/right individual speaker tags
    private const string BattleSpeakerObjectName = "speaker";
    private const string BattleLeftSpeakerPath  = "RootObject/Canvas/UIParent/message_parent(Clone)/parent_root/upper_parent/battle_message_window(Clone)/message_root/left/speaker";
    private const string BattleRightSpeakerPath = "RootObject/Canvas/UIParent/message_parent(Clone)/parent_root/upper_parent/battle_message_window(Clone)/message_root/right/speaker";

    private static readonly Vector3 HiddenPosition = new(-730f, -5580f, 0f);
    private static readonly Vector3 HiddenScale = Vector3.zero;

    [HarmonyPatch(typeof(MessageWindowController), nameof(MessageWindowController.SetEnableSpeker))]
    [HarmonyPostfix]
    private static void SetEnableSpekerPostfix(MessageWindowController __instance)
    {
        HideNormalSpeakerBase(__instance);
    }

    [HarmonyPatch(typeof(MessageWindowController), nameof(MessageWindowController.SetSpekerAnchor))]
    [HarmonyPostfix]
    private static void SetSpekerAnchorPostfix(MessageWindowController __instance)
    {
        HideNormalSpeakerBase(__instance);
    }

    private static void HideNormalSpeakerBase(MessageWindowController controller)
    {
        if (!KupoUIPRPlugin.HideSpeakerTagConfig.Value || controller == null)
        {
            return;
        }

        var view = controller.view;
        if (view == null)
        {
            return;
        }

        var spekerBase = view.spekerBase;
        if (spekerBase == null)
        {
            return;
        }

        spekerBase.transform.localPosition = HiddenPosition;
        spekerBase.transform.localScale = HiddenScale;
    }

    [HarmonyPatch(typeof(GameObject), nameof(GameObject.SetActive))]
    [HarmonyPostfix]
    private static void SetActivePostfix(GameObject __instance, bool value)
    {
        if (!KupoUIPRPlugin.HideSpeakerTagConfig.Value)
        {
            return;
        }

        if (__instance == null)
        {
            return;
        }

        // Battle message window — left and right speaker tags: force inactive
        if (__instance.name == BattleSpeakerObjectName)
        {
            if (MatchesHierarchyPath(__instance, BattleLeftSpeakerPath) ||
                MatchesHierarchyPath(__instance, BattleRightSpeakerPath))
            {
                if (value)
                {
                    __instance.SetActive(false);
                }
            }
        }
    }

    /// <summary>
    /// Walks up the transform hierarchy and checks that the path from a root
    /// child matching the expected path layout down to <paramref name="target"/> matches.
    /// </summary>
    private static bool MatchesHierarchyPath(GameObject target, string expectedPath)
    {
        var parts = expectedPath.Split('/');
        var current = target.transform;
        for (var i = parts.Length - 1; i >= 0; i--)
        {
            if (current == null || current.name != parts[i])
            {
                return false;
            }
            current = current.parent;
        }
        return true;
    }
}
