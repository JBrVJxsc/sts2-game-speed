using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GameSpeed;

/// <summary>
/// The chosen speed, stored in the mod's own file so the game's prefs.save is never touched: uninstalling the
/// mod leaves the game exactly as it was. Lives in &lt;user data&gt;/mod_configs/, the folder BaseLib uses for
/// mod configs.
/// </summary>
internal sealed class SpeedSettings
{
    private const string FileName = "GameSpeed.json";

    [JsonPropertyName("speed_index")]
    public int SpeedIndex { get; set; }

    public static string DefaultPath(string userDataDir) => Path.Combine(userDataDir, "mod_configs", FileName);

    /// <summary>
    /// Missing, unreadable or corrupt files fall back to 1x rather than failing: a speed setting is never worth
    /// blocking game start over.
    /// </summary>
    public static SpeedSettings Load(string path, Action<string>? warn = null)
    {
        try
        {
            if (!File.Exists(path)) return new SpeedSettings();
            return JsonSerializer.Deserialize<SpeedSettings>(File.ReadAllText(path)) ?? new SpeedSettings();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException)
        {
            warn?.Invoke($"Could not read {path}, using 1x: {e.Message}");
            return new SpeedSettings();
        }
    }

    /// <summary>
    /// Writes to a temp file then renames it over the target, so a crash mid-write can't leave a truncated file.
    /// </summary>
    public void Save(string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var temp = path + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(this));
        File.Move(temp, path, overwrite: true);
    }
}
