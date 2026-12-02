using System;
using System.Globalization;

namespace GameSpeed;

/// <summary>
/// The engine-free part of the speed model: the selectable steps, their labels, index clamping and the hit-stop
/// math. Kept separate from SpeedController so it can be unit-tested without Godot.
/// </summary>
internal static class SpeedSteps
{
    public static readonly float[] Values = { 1f, 1.5f, 2f, 3f, 4f, 5f };

    public static int Clamp(int index) => Math.Clamp(index, 0, Values.Length - 1);

    /// <summary>"1x", "1.5x", ... in every language: the game runs with InvariantCulture and does not localize
    /// numeric setting values.</summary>
    public static string Label(int index) =>
        Values[Clamp(index)].ToString("0.#", CultureInfo.InvariantCulture) + "x";

    /// <summary>
    /// NHitStop asks for <paramref name="vanillaScale"/> (0.1 at impact, easing back to 1.0). Scaling it by the
    /// chosen multiplier keeps the freeze's shape and ends at exactly that multiplier.
    /// </summary>
    public static float ScaleHitStop(float vanillaScale, int index) => vanillaScale * Values[Clamp(index)];
}
