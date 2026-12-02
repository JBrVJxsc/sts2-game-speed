using Godot;

namespace GameSpeed;

/// <summary>
/// The single owner of Engine.TimeScale while the mod is loaded.
///
/// Engine.TimeScale multiplies every delta-driven clock: SceneTreeTimer (which Cmd.Wait uses for every gameplay
/// pause), Tween, AnimationPlayer and _Process. Changing it speeds the whole game up uniformly, so nothing is
/// skipped, reordered or picked out. Audio playback is unaffected by design (Godot: "This does not affect audio
/// playback speed"), so sound effects keep their pitch.
///
/// The game's only other writer is NHitStop, the freeze-frame on heavy hits, which ramps the clock from 0.1 back
/// up to a hard-coded 1.0. HitStopPatch routes its value through <see cref="ApplyHitStopScale"/> so the freeze
/// plays relative to the chosen speed instead of resetting it to 1x.
/// </summary>
internal static class SpeedController
{
    private static int _index;

    public static int Index => _index;

    public static void SetIndex(int index)
    {
        _index = SpeedSteps.Clamp(index);
        Engine.TimeScale = SpeedSteps.Values[_index];
    }

    public static void ApplyHitStopScale(float vanillaScale)
    {
        Engine.TimeScale = SpeedSteps.ScaleHitStop(vanillaScale, _index);
    }
}
