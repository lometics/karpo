// A graph as the widget's background: the processor, the memory, the graphics, the network and
// the disk, and a share's chart, run across the whole widget — its whole width, and its whole
// height — and the words stand on them (docs\widgets.md §24).
//
// "graphs across the whole widget ... span the whole width and fade behind the text": the graph
// used to be a strip beside the reading on the bar and under it on a card or a line, and the
// widget's room was split between them. Now the graph is the ground the reading is written on, as
// Windows 11's Task Manager draws its small graphs and its Widgets board a share's card: one
// picture, with the words over it.
//
// What keeps the words legible is a soft fade: where the words stand the graph shows at a
// fraction of its strength, and past them it comes back to full over a short ramp. The fade is an
// opacity mask on the graph alone — a layer whose opacity is a gradient — never a band of the
// card's colour laid over it, because the ground under a widget is the bar's glass, a folder's
// card or a list's flyout, in either theme, and a band of any one colour is wrong on the others.
// The words are drawn after it, at full strength, so nothing here touches them.

using Karpo.Core;
using Karpo.Dock.Native;
using TerraFX.Interop.DirectX;

namespace Karpo.Dock.Graphs;

internal static unsafe class GraphBackdrop
{
    /// <summary>
    /// How much of the graph shows under the words: enough to read as the same graph running on,
    /// faint enough that a line crossing a figure is a tint behind it and not a stroke through it.
    /// §NEW-E2: the most of it — less where the words would not read on it (<see cref="Under"/>).
    /// </summary>
    public const float UnderWords = 0.28f;

    /// <summary>§NEW-E2: the steps <see cref="Under"/> gives way by.</summary>
    private const float UnderStep = 0.02f;

    /// <summary>§NEW-E2: the strengths between none and all of it a graph's pixel is weighed at: a line's edge, its fill.</summary>
    internal const int Shades = 16;

    /// <summary>§NEW-E2: what the words read at over the graph, at least: WCAG AA and what a pixel's rounding takes of it.</summary>
    internal const double Reads = ToneRules.TextContrast + 0.05;

    /// <summary>
    /// §NEW-E2 (the green "+0.36%" on a share's green chart read at 3:1): how much of a graph in <paramref name="graph"/>'s
    /// inks shows under words in <paramref name="words"/>' standing on <paramref name="grounds"/>: <see cref="UnderWords"/>
    /// where every one of them still reads at <see cref="Reads"/> on the graph's strongest pixel there, else the most that
    /// leaves them that — or what they read at on the ground bare, where that is less (§462's rule for a pattern: it gives
    /// way, fainter, else none).
    /// </summary>
    internal static float Under(ReadOnlySpan<Argb> grounds, ReadOnlySpan<DXGI_RGBA> graph, ReadOnlySpan<DXGI_RGBA> words)
    {
        for (var under = UnderWords; under > UnderStep / 2; under -= UnderStep)
        {
            if (Least(grounds, graph, words, under) >= 0)
            {
                return under;
            }
        }
        return 0;
    }

    /// <summary>
    /// §NEW-E2: the least any of <paramref name="words"/> reads at over <paramref name="graph"/> shown at
    /// <paramref name="under"/> on <paramref name="grounds"/>, past what it has to (<see cref="Reads"/>, or what it reads at
    /// bare where that is less): negative where one does not.
    /// </summary>
    internal static double Least(ReadOnlySpan<Argb> grounds, ReadOnlySpan<DXGI_RGBA> graph, ReadOnlySpan<DXGI_RGBA> words, float under)
    {
        var least = double.MaxValue;
        foreach (var ground in grounds)
        {
            foreach (var word in words)
            {
                var needed = Math.Min(Reads, ToneRules.Contrast(Seen(word, 1, ground), ground));
                foreach (var ink in graph)
                {
                    for (var shade = 1; shade <= Shades; shade++)
                    {
                        var surface = Seen(ink, under * shade / Shades, ground);
                        least = Math.Min(least, ToneRules.Contrast(Seen(word, 1, surface), surface) - needed);
                    }
                }
            }
        }
        return least + 1e-9;
    }

    /// <summary>
    /// §NEW-E2: <paramref name="ink"/> (a share's green or red) as words over <paramref name="graph"/> shown at
    /// <paramref name="under"/> on <paramref name="grounds"/> read in it at <see cref="Reads"/>: as it is where it does, else
    /// mixed towards white on a dark ground, black on a light one, the least that does (<see cref="ToneRules.Readable"/>).
    /// </summary>
    internal static DXGI_RGBA Readable(DXGI_RGBA ink, ReadOnlySpan<Argb> grounds, ReadOnlySpan<DXGI_RGBA> graph, float under, bool dark)
    {
        var surfaces = new Argb[grounds.Length * (1 + (graph.Length * Shades))];
        var count = 0;
        foreach (var ground in grounds)
        {
            surfaces[count++] = ground;
            foreach (var behind in graph)
            {
                for (var shade = 1; shade <= Shades; shade++)
                {
                    surfaces[count++] = Seen(behind, under * shade / Shades, ground);
                }
            }
        }
        var read = ToneRules.Readable(Seen(ink with { a = 1 }, 1, default), surfaces, dark, Reads);
        return new DXGI_RGBA(read.R / 255f, read.G / 255f, read.B / 255f, ink.a);
    }

    /// <summary>§NEW-E2: <paramref name="ink"/> at <paramref name="share"/> of its strength over the opaque <paramref name="under"/>, as a pixel has it.</summary>
    internal static Argb Seen(DXGI_RGBA ink, float share, Argb under)
    {
        var alpha = Math.Clamp(ink.a * share, 0, 1);
        static byte Of(float over, byte under, float alpha) => (byte)Math.Clamp(MathF.Round(under + (((over * 255) - under) * alpha), MidpointRounding.AwayFromZero), 0, 255);
        return new Argb(255, Of(ink.r, under.R, alpha), Of(ink.g, under.G, alpha), Of(ink.b, under.B, alpha));
    }

    /// <summary>§NEW-E2: the grounds of the look last asked for (<see cref="Grounds(in Look)"/>): a graph is drawn every second, a look dressed once.</summary>
    private sealed record Worn(Dressing Dressing, bool Mode, Argb[] Grounds);

    private static Worn? worn;

    /// <summary>
    /// §NEW-E2: what a widget's words on a bar drawn in <paramref name="look"/> stand on (<see cref="ToneRules.PlateSurfaces"/>:
    /// its card, the bar under a faint one or none); the system's window in high contrast.
    /// </summary>
    internal static Argb[] Grounds(in Look look)
    {
        if (look.HighContrast)
        {
            return [look.HcWindow.A > 0 ? new Argb(255, look.HcWindow.R, look.HcWindow.G, look.HcWindow.B) : ToneRules.WindowsBackground(look.Dark)];
        }
        var mode = look.Windows ?? look.Dark;
        var last = worn;
        if (last is null || last.Mode != mode || last.Dressing != look.Dressing)
        {
            worn = last = new Worn(look.Dressing, mode, ToneRules.PlateSurfaces(look.Dressing, mode));
        }
        return last.Grounds;
    }

    /// <summary>
    /// §NEW-E2: what a list's line's words stand on in <paramref name="style"/>: the background its look gives a folder's
    /// lines (<see cref="FolderFlyout.LineFill"/>; a see-through one over the panel's ground, which stands for the desktop's
    /// blur), §462 under its pattern's ink too; else the panel's ground, and a card of it.
    /// </summary>
    internal static Argb[] Grounds(in TileStyle style)
    {
        static Argb Of(Windows.UI.Color color) => new(color.A, color.R, color.G, color.B);
        var (theme, colors) = (style.Theme, style.Look.Colors);
        var ground = Of(theme.Base) with { A = 255 };
        Argb[] bare = !theme.HighContrast && colors.Card is { A: > 0 } && FolderFlyout.LineFill(theme, colors).Fill is { A: > 0 } fill
            ? [ToneRules.Blend(Of(fill), ground)]
            : theme.HighContrast ? [ground] : [ground, ToneRules.Blend(Of(theme.CardBackground), ground)];
        return !theme.HighContrast && colors.CardPattern is { } drawn ? [.. bare, .. bare.Select(surface => ToneRules.Blend(drawn.Ink, surface))] : bare;
    }

    /// <summary>
    /// The corner of the card a taskbar entry stands on (Layout.CardRadius: 6 DIP at the icon's
    /// scale, held between 4 and 6 DIP), so a graph reaching the entry's edges takes the card's
    /// curve; none on a connected or a floating bar, which wear no cards and whose widgets stand
    /// flush and square (<see cref="IslandStyle.Square"/>), so a graph runs into its
    /// neighbour's edge rather than rounding off before it.
    /// </summary>
    public static float BarRadius(in IslandStyle style)
    {
        if (style.Square)
        {
            return 0;
        }
        var unit = style.Icon > 0 ? style.Icon / 24f : style.Scale;
        return Math.Clamp(MathF.Round(6 * unit), MathF.Round(4 * style.Scale), MathF.Round(6 * style.Scale));
    }

    /// <summary>
    /// The graph across <paramref name="box"/>, drawn by <paramref name="draw"/>, faded where the
    /// words stand: each of <paramref name="words"/> is a stretch of the box — across it, or down
    /// it where <paramref name="down"/> — in px of the surface, over which the graph shows at
    /// <paramref name="under"/> (<see cref="UnderWords"/>, §NEW-E2 less where the words ask it: <see cref="Under"/>),
    /// coming back to full <paramref name="soft"/> px past either end.
    /// Clipped to the box, its corners rounded by <paramref name="radius"/>.
    /// </summary>
    public static void Paint(
        ID2D1DeviceContext* dc,
        D2D_RECT_F box,
        float radius,
        bool down,
        ReadOnlySpan<(float From, float To)> words,
        float soft,
        Action draw,
        float under = UnderWords)
    {
        if (box.right - box.left < 1 || box.bottom - box.top < 1)
        {
            return;
        }
        PaintWatch.Shape(box);
        if (PaintWatch.NoBackdrops)
        {
            return;
        }
        var start = down ? box.top : box.left;
        var end = down ? box.bottom : box.right;
        Span<(float At, float Alpha)> stops = stackalloc (float, float)[2 + (words.Length * 4)];
        var count = Stops(start, end, words, MathF.Max(1, soft), stops, under);

        ID2D1Factory* factory = null;
        ID2D1RoundedRectangleGeometry* shape = null;
        ID2D1GradientStopCollection* collection = null;
        ID2D1LinearGradientBrush* mask = null;
        var layered = false;
        try
        {
            D2D1_GRADIENT_STOP* gradient = stackalloc D2D1_GRADIENT_STOP[count];
            for (var index = 0; index < count; index++)
            {
                gradient[index] = new D2D1_GRADIENT_STOP
                {
                    position = (stops[index].At - start) / (end - start),
                    color = new DXGI_RGBA { r = 0, g = 0, b = 0, a = stops[index].Alpha },
                };
            }
            if (dc->CreateGradientStopCollection(gradient, (uint)count, D2D1_GAMMA.D2D1_GAMMA_1_0, D2D1_EXTEND_MODE.D2D1_EXTEND_MODE_CLAMP, &collection).SUCCEEDED)
            {
                var along = new D2D1_LINEAR_GRADIENT_BRUSH_PROPERTIES
                {
                    startPoint = down ? new D2D_POINT_2F(box.left, start) : new D2D_POINT_2F(start, box.top),
                    endPoint = down ? new D2D_POINT_2F(box.left, end) : new D2D_POINT_2F(end, box.top),
                };
                _ = dc->CreateLinearGradientBrush(&along, null, collection, &mask);
            }
            dc->GetFactory(&factory);
            if (radius > 0 && factory != null)
            {
                var rounded = new D2D1_ROUNDED_RECT { rect = box, radiusX = radius, radiusY = radius };
                _ = factory->CreateRoundedRectangleGeometry(&rounded, &shape);
            }
            var parameters = new D2D1_LAYER_PARAMETERS1
            {
                contentBounds = box,
                geometricMask = (ID2D1Geometry*)shape,
                maskAntialiasMode = D2D1_ANTIALIAS_MODE.D2D1_ANTIALIAS_MODE_PER_PRIMITIVE,
                maskTransform = D2D_MATRIX_3X2_F.Identity,
                opacity = 1,
                opacityBrush = (ID2D1Brush*)mask,
                layerOptions = D2D1_LAYER_OPTIONS1.D2D1_LAYER_OPTIONS1_NONE,
            };
            dc->PushLayer(&parameters, null);
            layered = true;
            var clip = box;
            dc->PushAxisAlignedClip(&clip, D2D1_ANTIALIAS_MODE.D2D1_ANTIALIAS_MODE_ALIASED);
            try
            {
                draw();
            }
            finally
            {
                dc->PopAxisAlignedClip();
            }
        }
        finally
        {
            if (layered)
            {
                dc->PopLayer();
            }
            ComUtil.Release(ref mask);
            ComUtil.Release(ref collection);
            ComUtil.Release(ref shape);
            ComUtil.Release(ref factory);
        }
    }

    /// <summary>
    /// The area under a graph's line, <paramref name="area"/>, in <paramref name="accent"/>: strongest
    /// at <paramref name="top"/>, where the line can reach, thinning to a breath at
    /// <paramref name="bottom"/>, as Windows' own small charts fill theirs. A flat fill made the
    /// lower half of a tall card one block of colour; the gradient keeps the line the thing that is
    /// read, and the ground under the words light.
    /// </summary>
    public static void Fill(ID2D1DeviceContext* dc, ID2D1Geometry* area, DXGI_RGBA accent, float top, float bottom)
    {
        D2D1_GRADIENT_STOP* stops = stackalloc D2D1_GRADIENT_STOP[2];
        stops[0] = new D2D1_GRADIENT_STOP { position = 0, color = accent with { a = accent.a * 0.36f } };
        stops[1] = new D2D1_GRADIENT_STOP { position = 1, color = accent with { a = accent.a * 0.06f } };
        ID2D1GradientStopCollection* collection = null;
        ID2D1LinearGradientBrush* brush = null;
        try
        {
            if (dc->CreateGradientStopCollection(stops, 2, D2D1_GAMMA.D2D1_GAMMA_2_2, D2D1_EXTEND_MODE.D2D1_EXTEND_MODE_CLAMP, &collection).FAILED)
            {
                return;
            }
            var along = new D2D1_LINEAR_GRADIENT_BRUSH_PROPERTIES
            {
                startPoint = new D2D_POINT_2F(0, top),
                endPoint = new D2D_POINT_2F(0, MathF.Max(bottom, top + 1)),
            };
            if (dc->CreateLinearGradientBrush(&along, null, collection, &brush).FAILED)
            {
                return;
            }
            dc->FillGeometry(area, (ID2D1Brush*)brush, null);
        }
        finally
        {
            ComUtil.Release(ref brush);
            ComUtil.Release(ref collection);
        }
    }

    /// <summary>
    /// The fade's stops from <paramref name="start"/> to <paramref name="end"/>, in order, into
    /// <paramref name="into"/>; how many. Each stretch of words holds the graph at
    /// <paramref name="under"/>, ramping to full over <paramref name="soft"/> px either side of it,
    /// and where two stretches' ramps meet the fainter of the two wins.
    /// </summary>
    internal static int Stops(float start, float end, ReadOnlySpan<(float From, float To)> words, float soft, Span<(float At, float Alpha)> into, float under = UnderWords)
    {
        Span<float> at = stackalloc float[2 + (words.Length * 4)];
        var count = 0;
        at[count++] = start;
        at[count++] = end;
        foreach (var (from, to) in words)
        {
            at[count++] = from - soft;
            at[count++] = from;
            at[count++] = to;
            at[count++] = to + soft;
        }
        var points = at[..count];
        points.Sort();
        var made = 0;
        foreach (var point in points)
        {
            var place = Math.Clamp(point, start, end);
            if (made > 0 && place - into[made - 1].At < 0.01f)
            {
                continue;
            }
            into[made++] = (place, Alpha(place, words, soft, under));
        }
        return made;
    }

    /// <summary>How strongly the graph shows at <paramref name="place"/>: 1 clear of the words, <paramref name="under"/> under them.</summary>
    internal static float Alpha(float place, ReadOnlySpan<(float From, float To)> words, float soft, float under = UnderWords)
    {
        var alpha = 1f;
        foreach (var (from, to) in words)
        {
            var away = place < from ? from - place : place > to ? place - to : 0;
            var shown = under + ((1 - under) * Math.Clamp(away / soft, 0, 1));
            alpha = MathF.Min(alpha, shown);
        }
        return alpha;
    }
}
