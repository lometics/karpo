// §804: the gauges of ⚙ › Karpo Pro, as Themia's Licence page has them (Karpo.Core\UsageGauge.cs says what each shows and where
// its arch runs): a gauge's name and its figures over it, side by side in the row's place. The panel draws the names, the arches'
// tracks and what is used of them — a full one in Windows' caution colour; one of no limit is a rainbow over its track, laid
// on by the compositor (GaugeRainbows) and passing along it slowly, still with animations off.

using System.Numerics;
using Karpo.Core;
using Karpo.Dock.Native;
using TerraFX.Interop.DirectX;
using TerraFX.Interop.Windows;
using Windows.UI;
using Windows.UI.Composition;

namespace Karpo.Dock;

/// <summary>§804: a gauge's metrics, DIP.</summary>
internal static class GaugeMetrics
{
    public const float Tall = 64;

    /// <summary>How thick the arch's line is.</summary>
    public const float Line = 13;

    /// <summary>How round its two corners are, outside.</summary>
    public const float Round = 24;

    /// <summary>The names' line and what stands under it.</summary>
    public const float Head = PanelMetrics.BodyLine + PanelMetrics.Gap;

    public const float Apart = PanelMetrics.Group;

    /// <summary>The points of <paramref name="gauge"/>'s arch from its box's corner (px), as far as <paramref name="share"/>.</summary>
    public static IReadOnlyList<(float X, float Y)> Arch(RectF box, float scale, double share) =>
        GaugeArch.Line(box.Width, box.Height, Line * scale, Round * scale, share);
}

internal sealed partial class PanelLayout
{
    /// <summary>§804: how many gauges stand side by side: all of up to three, four in pairs, more in threes.</summary>
    internal static int GaugesAcross(int count) => count == 4 ? 2 : Math.Clamp(count, 1, 3);

    private float GaugesTall(PanelRow row)
    {
        var lines = (row.Item.Gauges.Count + GaugesAcross(row.Item.Gauges.Count) - 1) / GaugesAcross(row.Item.Gauges.Count);
        return P(PanelMetrics.Label) + (lines * (P(GaugeMetrics.Head) + P(GaugeMetrics.Tall))) + ((lines - 1) * P(PanelMetrics.Gutter)) + P(PanelMetrics.Gutter);
    }

    /// <summary>§804: where each gauge of <paramref name="line"/> stands (page px): its names' line, and its arch under it.</summary>
    public IEnumerable<(UsageGauge Gauge, RectF Name, RectF Arch)> GaugesAt(PanelLine line)
    {
        var gauges = line.Row.Item.Gauges;
        var across = GaugesAcross(gauges.Count);
        var left = line.Rect.X + P(PanelMetrics.Gutter);
        var wide = MathF.Floor((line.Rect.Width - (2 * P(PanelMetrics.Gutter)) - ((across - 1) * P(GaugeMetrics.Apart))) / across);
        for (var at = 0; at < gauges.Count; at++)
        {
            var x = left + (at % across * (wide + P(GaugeMetrics.Apart)));
            var y = line.Rect.Y + P(PanelMetrics.Label) + (at / across * (P(GaugeMetrics.Head) + P(GaugeMetrics.Tall) + P(PanelMetrics.Gutter)));
            yield return (gauges[at], new RectF(x, y, wide, P(PanelMetrics.BodyLine)), new RectF(x, y + P(GaugeMetrics.Head), wide, P(GaugeMetrics.Tall)));
        }
    }
}

internal sealed unsafe partial class PanelPainter
{
    private void Gauges(PanelLine line, RectF at)
    {
        foreach (var (gauge, name, arch) in layout.GaugesAt(line))
        {
            var (dx, dy) = (at.X - line.Rect.X, at.Y - line.Rect.Y);
            var mid = name.Y + dy + (name.Height / 2);
            var said = Measure(gauge.Value, PanelMetrics.Body);
            Text(gauge.Value, name.Right + dx - said, mid, PanelMetrics.Body, theme.TextSecondary, most: said + 1);
            var room = name.Width - said - P(PanelMetrics.Gap);
            Text(gauge.Short is { } brief && Measure(gauge.Text, PanelMetrics.Body) > room ? brief : gauge.Text, name.X + dx, mid, PanelMetrics.Body, theme.Text, most: room);
            var box = arch with { X = arch.X + dx, Y = arch.Y + dy };
            Arch(box, 1, theme.ControlStroke);
            if (!gauge.Unlimited)
            {
                Arch(box, gauge.Share, gauge.Share >= 1 ? theme.Caution : theme.Accent);
            }
        }
    }

    private void Arch(RectF box, double share, Color ink)
    {
        using ComPtr<ID2D1Factory> factory = default;
        dc->GetFactory(factory.GetAddressOf());
        using var path = CutPath.Open(GaugeMetrics.Arch(box, layout.Scale, share), new Vector2(box.X, box.Y), factory.Get());
        if (path is not null)
        {
            PopupPaint.Way(dc, path.Path, P(GaugeMetrics.Line), Ink(ink));
        }
    }
}

/// <summary>
/// §804: the rainbows of the gauges of no limit over the page's surface, each where its arch is as the page is scrolled, cut to the
/// page: a line in a gradient of seven hues that comes round to its first, moved along by the compositor alone.
/// </summary>
internal sealed unsafe class GaugeRainbows(Compositor c) : IDisposable
{
    /// <summary>How long the rainbow takes to pass once: slow enough to be seen moving only when looked at.</summary>
    private static readonly TimeSpan Pass = TimeSpan.FromSeconds(14);

    private readonly List<IDisposable> made = [];
    private readonly List<ShapeVisual> arches = [];
    private ContainerVisual? layer;
    private InsetClip? clip;
    private Visual? over;
    private (float Wide, float Tall, float Scale, int Count, bool Moves) madeFor;

    /// <summary>Tests only: how many are shown.</summary>
    internal int Count => layer is { IsVisible: true } ? arches.Count : 0;

    public void Place(ContainerVisual into, Visual above, PanelLayout layout, bool moves)
    {
        var boxes = !layout.IsOpen ? [] : layout.Blocks.SelectMany(block => block.Lines).Where(line => line.Row.Kind == PanelRowKind.Gauges)
            .SelectMany(layout.GaugesAt).Where(each => each.Gauge.Unlimited).Select(each => layout.OnPanel(each.Arch)).ToList();
        if (boxes.Count == 0)
        {
            Clear();
            return;
        }
        var key = (boxes[0].Width, boxes[0].Height, layout.Scale, boxes.Count, moves);
        if (key != madeFor || layer is null)
        {
            Clear();
            madeFor = key;
            layer = Keep(c.CreateContainerVisual());
            layer.Clip = clip = Keep(c.CreateInsetClip());
            foreach (var box in boxes)
            {
                if (Rainbow(box, layout.Scale, moves) is { } arch)
                {
                    arches.Add(arch);
                    layer.Children.InsertAtTop(arch);
                }
            }
        }
        if (!ReferenceEquals(layer.Parent, into) || !ReferenceEquals(over, above))
        {
            LookPreviews.Quietly(() => layer.Parent?.Children.Remove(layer));
            into.Children.InsertAbove(layer, above);
            over = above;
        }
        var (size, insets) = LookPreviews.Cut(layout);
        layer.Size = size;
        (clip!.LeftInset, clip.TopInset, clip.RightInset, clip.BottomInset) = insets;
        foreach (var (arch, box) in arches.Zip(boxes))
        {
            arch.Offset = new Vector3(box.X, box.Y, 0);
        }
    }

    private ShapeVisual? Rainbow(RectF box, float scale, bool moves)
    {
        using var way = CutPath.Open(GaugeMetrics.Arch(box, scale, 1), Vector2.Zero);
        if (way?.ForCompositor() is not { } path)
        {
            return null;
        }
        var brush = Keep(c.CreateLinearGradientBrush());
        (brush.MappingMode, brush.ExtendMode) = (CompositionMappingMode.Absolute, CompositionGradientExtendMode.Wrap);
        (brush.StartPoint, brush.EndPoint) = (Vector2.Zero, new Vector2(box.Width, 0));
        var hues = GaugeArch.Rainbow;
        for (var at = 0; at <= hues.Count; at++)
        {
            var hue = hues[at % hues.Count];
            brush.ColorStops.Add(Keep(c.CreateColorGradientStop(at / (float)hues.Count, Color.FromArgb(hue.A, hue.R, hue.G, hue.B))));
        }
        var line = Keep(c.CreateSpriteShape(Keep(c.CreatePathGeometry(path))));
        line.StrokeBrush = brush;
        line.StrokeThickness = GaugeMetrics.Line * scale;
        line.StrokeStartCap = line.StrokeEndCap = CompositionStrokeCap.Round;
        line.StrokeLineJoin = CompositionStrokeLineJoin.Round;
        var visual = Keep(c.CreateShapeVisual());
        visual.Size = new Vector2(box.Width, box.Height);
        visual.Shapes.Add(line);
        if (moves)
        {
            var pass = Keep(c.CreateVector2KeyFrameAnimation());
            var straight = Keep(MotionEase.Straight(c));
            pass.InsertKeyFrame(0, Vector2.Zero);
            pass.InsertKeyFrame(1, new Vector2(box.Width, 0), straight);
            (pass.Duration, pass.IterationBehavior) = (Pass, AnimationIterationBehavior.Forever);
            brush.StartAnimation("Offset", pass);
        }
        return visual;
    }

    private void Clear()
    {
        if (layer is { } gone)
        {
            LookPreviews.Quietly(() => gone.Parent?.Children.Remove(gone));
        }
        for (var at = made.Count - 1; at >= 0; at--)
        {
            LookPreviews.Quietly(made[at].Dispose);
        }
        made.Clear();
        arches.Clear();
        (layer, clip, over, madeFor) = (null, null, null, default);
    }

    public void Dispose() => Clear();

    private T Keep<T>(T value)
        where T : IDisposable
    {
        made.Add(value);
        return value;
    }
}
