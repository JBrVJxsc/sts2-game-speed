using System;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;

namespace GameSpeed;

[ModInitializer(nameof(Initialize))]
public static class ModEntry
{
    public const string ModId = "GameSpeed";

    private static string _settingsPath = "";

    public static void Initialize()
    {
        _settingsPath = SpeedSettings.DefaultPath(OS.GetUserDataDir());
        var settings = SpeedSettings.Load(_settingsPath, message => Log.Warn($"[{ModId}] {message}"));
        SpeedController.SetIndex(settings.SpeedIndex);
        GameSpeedPaginator.SpeedChanged += OnSpeedChanged;

        new Harmony(ModId).PatchAll(typeof(ModEntry).Assembly);
        Log.Info($"[{ModId}] Initialized at {SpeedSteps.Label(SpeedController.Index)}");
    }

    private static void OnSpeedChanged(int index)
    {
        SpeedController.SetIndex(index);
        try
        {
            new SpeedSettings { SpeedIndex = SpeedController.Index }.Save(_settingsPath);
        }
        catch (Exception e)
        {
            // The speed still applies for this session; only persistence failed.
            Log.Error($"[{ModId}] Could not save speed to {_settingsPath}: {e}");
        }
    }
}
