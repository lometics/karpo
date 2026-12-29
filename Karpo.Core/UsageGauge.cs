// §804: what is used of the free version as gauges, as Themia's Licence page has them: an arch — up the left, over the top, down
// the right, its corners round — filled from the left as far as is used; with Pro full, in a rainbow that passes along it. The
// arch's middle line is worked out here, so the tests hold it; the settings panel strokes it (SettingsPanel.Gauges.cs, GaugeRainbows).

namespace Karpo.Core;

/// <summary>
/// One gauge: what it counts (<paramref name="Text"/>), its figures (<paramref name="Value"/>: "12 of 20", "12 · Unlimited"), how
/// much of it is used (<paramref name="Share"/>, 1 for full), and whether there is no limit at all (<paramref name="Unlimited"/>).
/// </summary>
public sealed record UsageGauge(string Text, string Value, double Share, bool Unlimited = false)
{
    /// <summary>What it says where <see cref="Text"/> has no room ("Default" for "Default · Widgets"); null for the same, cut short.</summary>
    public string? Short { get; init; }
}

/// <summary>§804: a gauge's arch, pure.</summary>
public static class GaugeArch
{
    /// <summary>How finely a corner is walked.</summary>
    private const int Steps = 24;

    /// <summary>The rainbow of a gauge of no limit: seven soft hues of one lightness, Themia's.</summary>
    public static readonly IReadOnlyList<Argb> Rainbow =
    [
        new(255, 0xF1, 0x87, 0x90), new(255, 0xE6, 0x96, 0x4F), new(255, 0xC5, 0xA9, 0x3B), new(255, 0x69, 0xC2, 0x7E),
        new(255, 0x07, 0xBF, 0xDE), new(255, 0x82, 0xA8, 0xFD), new(255, 0xCF, 0x8F, 0xDE),
    ];

    /// <summary>
    /// The middle line of an arch <paramref name="line"/> thick in a <paramref name="wide"/> × <paramref name="tall"/> box, its
    /// corners <paramref name="round"/> outside, from its left foot as far as <paramref name="share"/> of its length; the line's
    /// round ends stay inside the box. Nothing for no share or no room.
    /// </summary>
    public static IReadOnlyList<(float X, float Y)> Line(float wide, float tall, float line, float round, double share)
    {
        var half = line / 2;
        var (right, foot) = (wide - half, tall - half);
        var r = Math.Clamp(round - half, 0, MathF.Max(0, MathF.Min((right - half) / 2, foot - half)));
        if (share <= 0 || right <= half || foot <= half)
        {
            return [];
        }
        List<(float X, float Y)> way = [(half, foot)];
        for (var step = 0; step <= Steps; step++)
        {
            var (sin, cos) = MathF.SinCos(MathF.PI / 2 * step / Steps);
            way.Add((half + r - (r * cos), half + r - (r * sin)));
        }
        for (var step = 0; step <= Steps; step++)
        {
            var (sin, cos) = MathF.SinCos(MathF.PI / 2 * step / Steps);
            way.Add((right - r + (r * sin), half + r - (r * cos)));
        }
        way.Add((right, foot));

        static float Apart((float X, float Y) a, (float X, float Y) b) => MathF.Sqrt(((b.X - a.X) * (b.X - a.X)) + ((b.Y - a.Y) * (b.Y - a.Y)));
        var left = way.Zip(way.Skip(1), Apart).Sum() * (float)Math.Min(1, share);
        List<(float X, float Y)> shown = [way[0]];
        for (var at = 1; at < way.Count && left > 0; at++)
        {
            var (from, to) = (way[at - 1], way[at]);
            var leg = Apart(from, to);
            var part = leg <= 0 ? 1 : MathF.Min(1, left / leg);
            shown.Add((from.X + ((to.X - from.X) * part), from.Y + ((to.Y - from.Y) * part)));
            left -= leg;
        }
        return shown;
    }
}
