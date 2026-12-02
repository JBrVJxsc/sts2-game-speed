using System.Collections.Generic;
using MegaCrit.Sts2.Core.Localization;

namespace GameSpeed;

/// <summary>
/// The row label, keyed by the game's three-letter language codes (LocManager._supportedLanguages). Kept out of
/// the game's LocTables because LocManager rebuilds them from disk on every language change. The values on the
/// row itself ("1x", "1.5x", ...) are numbers and are not localized, matching the game's own numeric settings.
/// </summary>
internal static class Strings
{
    public const string RowLabelKey = "row_label";

    private const string Fallback = "eng";

    private static readonly Dictionary<string, Dictionary<string, string>> Table = new()
    {
        ["eng"] = new() { [RowLabelKey] = "Game Speed" },
        ["zhs"] = new() { [RowLabelKey] = "游戏速度" },
        ["zht"] = new() { [RowLabelKey] = "遊戲速度" },
        ["jpn"] = new() { [RowLabelKey] = "ゲーム速度" },
        ["kor"] = new() { [RowLabelKey] = "게임 속도" },
        ["deu"] = new() { [RowLabelKey] = "Spielgeschwindigkeit" },
        ["fra"] = new() { [RowLabelKey] = "Vitesse du jeu" },
        ["esp"] = new() { [RowLabelKey] = "Velocidad del juego" },
        ["spa"] = new() { [RowLabelKey] = "Velocidad del juego" },
        ["ptb"] = new() { [RowLabelKey] = "Velocidade do jogo" },
        ["ita"] = new() { [RowLabelKey] = "Velocità di gioco" },
        ["pol"] = new() { [RowLabelKey] = "Prędkość gry" },
        ["rus"] = new() { [RowLabelKey] = "Скорость игры" },
        ["tur"] = new() { [RowLabelKey] = "Oyun Hızı" },
        ["ind"] = new() { [RowLabelKey] = "Kecepatan Permainan" },
        ["tha"] = new() { [RowLabelKey] = "ความเร็วเกม" },
        ["ara"] = new() { [RowLabelKey] = "سرعة اللعبة" },
    };

    public static IEnumerable<string> Languages => Table.Keys;

    public static IEnumerable<string> KeysFor(string language) => Table[language].Keys;

    public static string Get(string key) => Get(LocManager.Instance?.Language ?? Fallback, key);

    public static string Get(string language, string key)
    {
        if (Table.TryGetValue(language, out var entries) && entries.TryGetValue(key, out var text))
        {
            return text;
        }
        return Table[Fallback][key];
    }
}
