using System;
using Godot;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes.Screens.Settings;

namespace GameSpeed;

/// <summary>
/// The left/right selector on the Game Speed row. Modelled directly on the game's NScreenshakePaginator: the
/// vanilla NSettingsPaginatorArrow / NPaginateArrow children find their paginator with GetParent&lt;NPaginator&gt;()
/// and call PageLeft/PageRight, so mouse, keyboard and controller paging all work through the base class.
/// </summary>
public partial class GameSpeedPaginator : NPaginator, IResettableSettingNode
{
    /// <summary>Raised after the user picks a new speed, with the new step index.</summary>
    public static event Action<int>? SpeedChanged;

    public override void _Ready()
    {
        // NPaginator._Ready throws for subclasses by design ("Use ConnectSignals() instead").
        ConnectSignals();
        _options.Clear();
        for (var i = 0; i < SpeedSteps.Values.Length; i++)
        {
            _options.Add(SpeedSteps.Label(i));
        }
        SetFromSettings();
    }

    public void SetFromSettings()
    {
        _currentIndex = SpeedController.Index;
        _label.SetTextAutoSize(_options[_currentIndex]);
    }

    protected override void OnIndexChanged(int index)
    {
        _currentIndex = index;
        _label.SetTextAutoSize(_options[index]);
        Log.Info($"[GameSpeed] Speed set to {SpeedSteps.Label(index)}");
        SpeedChanged?.Invoke(index);
    }
}
