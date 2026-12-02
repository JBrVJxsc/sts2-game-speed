using System.Globalization;
using GameSpeed;
using Xunit;

namespace GameSpeed.Tests;

public class SpeedStepsTests
{
    [Fact]
    public void Offers_exactly_the_agreed_steps_in_order()
    {
        Assert.Equal(new[] { 1f, 1.5f, 2f, 3f, 4f, 5f }, SpeedSteps.Values);
    }

    [Fact]
    public void First_step_is_vanilla_speed()
    {
        // Index 0 must be 1x so a missing or reset settings file plays the game exactly as shipped.
        Assert.Equal(1f, SpeedSteps.Values[0]);
    }

    [Theory]
    [InlineData(0, "1x")]
    [InlineData(1, "1.5x")]
    [InlineData(2, "2x")]
    [InlineData(3, "3x")]
    [InlineData(4, "4x")]
    [InlineData(5, "5x")]
    public void Labels_are_compact_multipliers(int index, string expected)
    {
        Assert.Equal(expected, SpeedSteps.Label(index));
    }

    [Fact]
    public void Labels_ignore_the_thread_culture()
    {
        var previous = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("de-DE");
        try
        {
            Assert.Equal("1.5x", SpeedSteps.Label(1));
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }

    [Theory]
    [InlineData(-5, 0)]
    [InlineData(-1, 0)]
    [InlineData(0, 0)]
    [InlineData(5, 5)]
    [InlineData(6, 5)]
    [InlineData(99, 5)]
    public void Out_of_range_indices_clamp(int index, int expected)
    {
        Assert.Equal(expected, SpeedSteps.Clamp(index));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(5)]
    public void Hit_stop_ends_at_the_chosen_speed_not_at_1x(int index)
    {
        // NHitStop finishes every freeze with SetTimeScale(1f). That must land on the user's speed.
        Assert.Equal(SpeedSteps.Values[index], SpeedSteps.ScaleHitStop(1f, index));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    [InlineData(5)]
    public void Hit_stop_keeps_its_relative_depth(int index)
    {
        // The freeze bottoms out at 10% of normal speed; relative to the chosen speed it must still be 10%.
        var bottom = SpeedSteps.ScaleHitStop(0.1f, index);
        Assert.Equal(0.1f, bottom / SpeedSteps.Values[index], precision: 5);
    }
}
