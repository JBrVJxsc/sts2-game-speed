using System;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes.Vfx.Utilities;

namespace GameSpeed;

/// <summary>
/// NHitStop.SetTimeScale is the game's only write to Engine.TimeScale. It drives the freeze-frame on heavy hits:
/// 0.1 at impact, easing back to a hard-coded 1.0. Left alone it would reset any speed-up to 1x after the first
/// big hit, which is the "speed randomly drops back to normal" bug other speed mods paper over with a polling
/// watchdog. Here the value is scaled by the chosen speed instead, so the freeze keeps its shape and finishes at
/// exactly the selected speed.
/// </summary>
[HarmonyPatch(typeof(NHitStop), "SetTimeScale")]
internal static class HitStopPatch
{
    [HarmonyPrefix]
    private static bool Prefix(float timeScale)
    {
        try
        {
            SpeedController.ApplyHitStopScale(timeScale);
            return false;
        }
        catch (Exception e)
        {
            Log.Error($"[GameSpeed] Hit-stop scaling failed, using vanilla: {e}");
            return true;
        }
    }
}
