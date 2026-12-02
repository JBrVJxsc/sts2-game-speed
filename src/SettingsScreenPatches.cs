using System;
using System.Runtime.CompilerServices;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes.Screens.Settings;
using MegaCrit.Sts2.addons.mega_text;

namespace GameSpeed;

/// <summary>
/// Adds a "Game Speed" row directly under the vanilla Fast Mode row in Settings → General.
///
/// The row is a duplicate of the vanilla Screen Shake row, so it gets the exact same layout, fonts, arrows and
/// focus visuals. The only thing replaced is the paginator: the duplicate's NScreenshakePaginator is swapped for
/// a GameSpeedPaginator before the row enters the scene tree, so its _Ready never runs and it can never write
/// the screen-shake setting.
/// </summary>
[HarmonyPatch]
internal static class SettingsScreenPatches
{
    private const string RowName = "GameSpeed";

    [HarmonyPatch(typeof(NSettingsScreen), "_Ready")]
    [HarmonyPostfix]
    private static void ReadyPostfix(NSettingsScreen __instance)
    {
        try
        {
            AddGameSpeedRow(__instance);
        }
        catch (Exception e)
        {
            // Never break the vanilla Settings screen: worst case the row is just missing.
            Log.Error($"[GameSpeed] Failed to add the Game Speed row: {e}");
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void AddGameSpeedRow(NSettingsScreen screen)
    {
        var content = screen.GetNode<NSettingsPanel>("%GeneralSettings").Content;
        if (content.GetNodeOrNull(RowName) != null) return;

        var fastModeRow = content.GetNode<Control>("FastMode");
        var fastModeTickbox = fastModeRow.GetNode<Control>("FastModeTickbox");
        var screenshakeRow = content.GetNode<Control>("Screenshake");
        var divider = content.GetNode<Control>("CombatSpeedDivider");

        var row = (Control)screenshakeRow.Duplicate();
        row.Name = RowName;
        var paginator = ReplacePaginator(row);
        var rowDivider = (Control)divider.Duplicate();
        rowDivider.Name = RowName + "Divider";

        // Vanilla layout is divider, row, divider, row...: put ours as [divider][Game Speed] right after Fast Mode.
        var at = fastModeRow.GetIndex() + 1;
        content.AddChild(rowDivider);
        content.MoveChild(rowDivider, at);
        content.AddChild(row);
        content.MoveChild(row, at + 1);

        row.GetNode<MegaRichTextLabel>("Label").Text = Strings.Get(Strings.RowLabelKey);
        SpliceIntoFocusChain(fastModeTickbox, paginator);
    }

    /// <summary>
    /// Controller focus between rows is wired by hand in the scene (Fast Mode's down-neighbour is a fixed path).
    /// Insert the paginator between Fast Mode and whatever Fast Mode pointed down to, in both directions.
    /// </summary>
    private static void SpliceIntoFocusChain(Control above, Control inserted)
    {
        var belowPath = above.FocusNeighborBottom;
        var below = belowPath.IsEmpty ? null : above.GetNodeOrNull<Control>(belowPath);

        inserted.FocusNeighborLeft = inserted.GetPath();
        inserted.FocusNeighborRight = inserted.GetPath();
        inserted.FocusNeighborTop = above.GetPath();
        above.FocusNeighborBottom = inserted.GetPath();

        if (below != null)
        {
            inserted.FocusNeighborBottom = below.GetPath();
            if (below.GetNodeOrNull<Control>(below.FocusNeighborTop) == above)
            {
                below.FocusNeighborTop = inserted.GetPath();
            }
        }
    }

    /// <summary>
    /// Moves the duplicated paginator's visual children (label, vfx label, arrows, selection reticle) onto a new
    /// GameSpeedPaginator that takes the old node's place, name and layout. Must run before <paramref name="row"/>
    /// is added to the tree, so the discarded NScreenshakePaginator is freed without ever being readied.
    /// </summary>
    private static GameSpeedPaginator ReplacePaginator(Control row)
    {
        var old = row.GetNode<NPaginator>("Paginator");
        var replacement = new GameSpeedPaginator
        {
            Name = old.Name,
            LayoutMode = old.LayoutMode,
            CustomMinimumSize = old.CustomMinimumSize,
            SizeFlagsHorizontal = old.SizeFlagsHorizontal,
            SizeFlagsVertical = old.SizeFlagsVertical,
            FocusMode = old.FocusMode,
            MouseFilter = old.MouseFilter,
        };

        foreach (var child in old.GetChildren())
        {
            old.RemoveChild(child);
            replacement.AddChild(child);
        }
        // %Label and %VfxLabel are unique-in-owner names nested under LabelContainer/Mask, resolved through their
        // owner (the old paginator root). Hand those nodes to the new root. Nodes inside instanced sub-scenes (the
        // arrow buttons' own children) are owned by that instance and must keep their owner.
        TransferOwnership(replacement, from: old, to: replacement);

        var index = old.GetIndex();
        row.RemoveChild(old);
        old.Free();
        row.AddChild(replacement);
        row.MoveChild(replacement, index);
        replacement.Owner = row;
        return replacement;
    }

    private static void TransferOwnership(Node node, Node from, Node to)
    {
        foreach (var child in node.GetChildren())
        {
            if (child.Owner == from) child.Owner = to;
            TransferOwnership(child, from, to);
        }
    }
}
