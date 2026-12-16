using System;
using System.Linq;
using System.Numerics;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Bindings.ImGui;
using FFXIVClientStructs.FFXIV.Client.UI;
using FFXIVClientStructs.FFXIV.Client.UI.Misc;
using FFXIVClientStructs.FFXIV.Component.GUI;
using XIVCombo.Attributes;
using XIVCombo.Combos;

namespace XIVCombo.Interface;

/// <summary>
/// Draws positional requirement arrows (← / ↓) over hotbar slots whose action has an
/// active display-icon override. Execution still uses the real skill — this is overlay only.
/// </summary>
internal sealed class PositionalHintOverlay
{
    private static readonly string[] HotbarAddonNames =
    [
        .. Enumerable.Range(0, 10).Select(i => i == 0 ? "_ActionBar" : $"_ActionBar{i:D2}"),
        "_ActionCross",
        "_ActionDoubleCrossL",
        "_ActionDoubleCrossR",
    ];

    // Overlay colors (ARGB). Independent of the green/orange correctness tint on the icon.
    private const uint ArrowColor = 0xFFFFFFFF;
    private const uint ArrowShadow = 0xA0000000;

    public unsafe void Draw()
    {
        if (!Service.Configuration.EnablePlugin)
            return;
        if (!Service.Configuration.IsEnabled(CustomComboPreset.PositionalHintFeature))
            return;

        var icons = Service.IconReplacer?.ActiveDisplayIcons;
        if (icons is null || icons.Count == 0)
            return;

        if (Service.ObjectTable.LocalPlayer is null)
            return;

        try
        {
            var drawList = ImGui.GetForegroundDrawList();

            foreach (var addonName in HotbarAddonNames)
            {
                var wrapper = Service.GameGui.GetAddonByName(addonName);
                if (wrapper.IsNull)
                    continue;

                var addon = (AddonActionBarBase*)wrapper.Address;
                if (addon->SlotCount == 0)
                    continue;

                var hotbarModule = RaptureHotbarModule.Instance();
                if (hotbarModule is null)
                    continue;

                var hotbarId = addon->RaptureHotbarId;

                for (var si = 0; si < addon->SlotCount; si++)
                {
                    var hotbarSlot = hotbarModule->GetSlotById(hotbarId, (uint)si);
                    if (hotbarSlot is null ||
                        hotbarSlot->CommandType != RaptureHotbarModule.HotbarSlotType.Action ||
                        !icons.TryGetValue(hotbarSlot->CommandId, out var arrowIcon))
                    {
                        continue;
                    }

                    var imageNode = GetIconImageNode(addon, si);
                    if (imageNode is null)
                        continue;

                    // Screen position of the icon node (AtkResNode fields).
                    var x = imageNode->ScreenX;
                    var y = imageNode->ScreenY;
                    var w = imageNode->Width;
                    var h = imageNode->Height;
                    if (w <= 0 || h <= 0)
                        continue;

                    var cx = x + w * 0.5f;
                    var cy = y + h * 0.45f;
                    var scale = Math.Clamp(Math.Min(w, h) / 40f, 0.7f, 2.0f);

                    if (arrowIcon == IconsComboAttribute.ArrowDown)
                        DrawDownArrow(drawList, cx, cy, scale);
                    else
                        DrawLeftArrow(drawList, cx, cy, scale);
                }
            }
        }
        catch (Exception ex)
        {
            Service.PluginLog.Error(ex, "Positional hint overlay failed");
        }
    }

    private static unsafe AtkImageNode* GetIconImageNode(AddonActionBarBase* addon, int si)
    {
        if (si < 0 || si >= addon->SlotCount)
            return null;

        var dragDrop = addon->ActionBarSlotVector[si].ComponentDragDrop;
        if (dragDrop is null)
            return null;

        var iconComponent = dragDrop->AtkComponentIcon;
        if (iconComponent is null)
            return null;

        return iconComponent->IconImage;
    }

    private static void DrawLeftArrow(ImDrawListPtr drawList, float cx, float cy, float s)
    {
        // Shaft + head pointing left (侧身 ←)
        var tip = new Vector2(cx - 12 * s, cy);
        var tail = new Vector2(cx + 10 * s, cy);
        var headUp = new Vector2(cx - 4 * s, cy - 7 * s);
        var headDown = new Vector2(cx - 4 * s, cy + 7 * s);

        drawList.AddLine(tail, tip, ArrowShadow, 3.5f * s);
        drawList.AddLine(tip, headUp, ArrowShadow, 3.5f * s);
        drawList.AddLine(tip, headDown, ArrowShadow, 3.5f * s);

        drawList.AddLine(tail, tip, ArrowColor, 2.5f * s);
        drawList.AddLine(tip, headUp, ArrowColor, 2.5f * s);
        drawList.AddLine(tip, headDown, ArrowColor, 2.5f * s);
    }

    private static void DrawDownArrow(ImDrawListPtr drawList, float cx, float cy, float s)
    {
        // Shaft + head pointing down (背身 ↓)
        var tip = new Vector2(cx, cy + 12 * s);
        var tail = new Vector2(cx, cy - 10 * s);
        var headLeft = new Vector2(cx - 7 * s, cy + 4 * s);
        var headRight = new Vector2(cx + 7 * s, cy + 4 * s);

        drawList.AddLine(tail, tip, ArrowShadow, 3.5f * s);
        drawList.AddLine(tip, headLeft, ArrowShadow, 3.5f * s);
        drawList.AddLine(tip, headRight, ArrowShadow, 3.5f * s);

        drawList.AddLine(tail, tip, ArrowColor, 2.5f * s);
        drawList.AddLine(tip, headLeft, ArrowColor, 2.5f * s);
        drawList.AddLine(tip, headRight, ArrowColor, 2.5f * s);
    }
}
