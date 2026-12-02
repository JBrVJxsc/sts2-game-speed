using System;
using System.IO;
using GameSpeed;
using Xunit;

namespace GameSpeed.Tests;

public sealed class SpeedSettingsTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "gamespeed-tests-" + Guid.NewGuid().ToString("N"));

    private string SettingsPath => SpeedSettings.DefaultPath(_dir);

    public void Dispose()
    {
        if (Directory.Exists(_dir)) Directory.Delete(_dir, recursive: true);
    }

    [Fact]
    public void Lives_in_the_mod_configs_folder()
    {
        Assert.Equal(Path.Combine(_dir, "mod_configs", "GameSpeed.json"), SettingsPath);
    }

    [Fact]
    public void Missing_file_means_1x()
    {
        Assert.Equal(0, SpeedSettings.Load(SettingsPath).SpeedIndex);
    }

    [Fact]
    public void Round_trips_the_chosen_speed()
    {
        new SpeedSettings { SpeedIndex = 4 }.Save(SettingsPath);
        Assert.Equal(4, SpeedSettings.Load(SettingsPath).SpeedIndex);
    }

    [Fact]
    public void Save_creates_the_folder()
    {
        Assert.False(Directory.Exists(Path.GetDirectoryName(SettingsPath)));
        new SpeedSettings { SpeedIndex = 1 }.Save(SettingsPath);
        Assert.True(File.Exists(SettingsPath));
    }

    [Fact]
    public void Save_leaves_no_temp_file_behind()
    {
        new SpeedSettings { SpeedIndex = 2 }.Save(SettingsPath);
        new SpeedSettings { SpeedIndex = 3 }.Save(SettingsPath);
        Assert.False(File.Exists(SettingsPath + ".tmp"));
        Assert.Equal(3, SpeedSettings.Load(SettingsPath).SpeedIndex);
    }

    [Theory]
    [InlineData("")]
    [InlineData("not json")]
    [InlineData("{\"speed_index\": \"fast\"}")]
    [InlineData("{")]
    public void Corrupt_file_falls_back_to_1x_and_warns(string contents)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);
        File.WriteAllText(SettingsPath, contents);
        string? warning = null;

        var settings = SpeedSettings.Load(SettingsPath, w => warning = w);

        Assert.Equal(0, settings.SpeedIndex);
        Assert.NotNull(warning);
    }

    [Fact]
    public void Uses_a_stable_snake_case_key()
    {
        // The on-disk key is part of the contract: renaming the C# property must not orphan saved settings.
        new SpeedSettings { SpeedIndex = 5 }.Save(SettingsPath);
        Assert.Equal("{\"speed_index\":5}", File.ReadAllText(SettingsPath));
    }
}
