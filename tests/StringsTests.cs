using System.Collections.Generic;
using System.Linq;
using GameSpeed;
using MegaCrit.Sts2.Core.Localization;
using Xunit;

namespace GameSpeed.Tests;

public class StringsTests
{
    // Mirrors LocManager._supportedLanguages in the game.
    private static readonly string[] GameLanguages =
    {
        "eng", "ara", "zhs", "zht", "deu", "esp", "fra", "ind", "ita",
        "jpn", "kor", "pol", "ptb", "rus", "spa", "tha", "tur",
    };

    public static IEnumerable<object[]> AllLanguages() => GameLanguages.Select(l => new object[] { l });

    [Fact]
    public void Covers_exactly_the_games_supported_languages()
    {
        Assert.Equal(GameLanguages.OrderBy(l => l), Strings.Languages.OrderBy(l => l));
    }

    [Theory]
    [MemberData(nameof(AllLanguages))]
    public void Every_language_has_a_non_blank_row_label_and_nothing_else(string language)
    {
        Assert.Equal(new[] { Strings.RowLabelKey }, Strings.KeysFor(language));
        Assert.False(string.IsNullOrWhiteSpace(Strings.Get(language, Strings.RowLabelKey)));
    }

    [Theory]
    [MemberData(nameof(AllLanguages))]
    public void Row_label_has_no_markup_or_placeholders(string language)
    {
        // The label is assigned to RichTextLabel.Text directly; stray brackets would render as BBCode.
        var label = Strings.Get(language, Strings.RowLabelKey);
        Assert.DoesNotContain("{", label);
        Assert.DoesNotContain("[", label);
    }

    [Fact]
    public void Unknown_language_falls_back_to_english()
    {
        Assert.Equal("Game Speed", Strings.Get("xx-not-a-language", Strings.RowLabelKey));
    }

    [Fact]
    public void Follows_the_current_game_language()
    {
        LocManager.Instance = new LocManager { Language = "zhs" };
        try
        {
            Assert.Equal("游戏速度", Strings.Get(Strings.RowLabelKey));
        }
        finally
        {
            LocManager.Instance = null;
        }
    }
}
