// §NEW-E2: a share's words over its own chart. The green "+0.36%" on the green chart behind it read at 3:1 on the bar: the
// chart is the widget's ground (§24) at a fraction of its strength under the words, and a move's colour is the chart's.
// Now the fraction is computed — the most that leaves the look's own text readable (GraphBackdrop.Under) — and the change
// is written in its colour as it reads there (GraphBackdrop.Readable). Held here for every palette, dark and light,
// Windows' own look and high contrast, up, down, flat and stale, a line and candles: by the rule (no window), and on
// the pixels the face draws (KARPO_UI_TESTS=1; market-contrast-<dark|light>-<100|150>.png to KARPO_PNG_DIR, and
// market-contrast.txt, what each look reads at).

using System.Globalization;
using Karpo.Core;
using Karpo.Dock;
using Karpo.Dock.Graphs;
using Karpo.Dock.Markets;
using Karpo.Dock.Native;
using Karpo.Tests.Folders;
using Karpo.Tests.Forecasts;
using Karpo.Tests.Islands;
using TerraFX.Interop.DirectX;
using TerraFX.Interop.Windows;
using static Karpo.Tests.Islands.Offscreen;
using Color = Windows.UI.Color;

namespace Karpo.Tests.Markets;

public sealed unsafe class MarketContrastTests
{
    /// <summary>Every look a bar is drawn in: Windows' own, each palette worn, dark and light, and high contrast.</summary>
    internal static List<(string Name, Look Look)> Looks()
    {
        List<(string, Look)> looks = [];
        foreach (var dark in new[] { true, false })
        {
            var windows = TestLooks.LookFor(dark);
            var mode = dark ? "dark" : "light";
            looks.Add(($"windows-{mode}", windows));
            foreach (var palette in LookPalettes.All)
            {
                var config = new Config();
                _ = LookPalettes.Wear(config, palette);
                looks.Add(($"{palette.Id}-{mode}", windows.Wearing(config)));
            }
        }
        looks.Add(("high-contrast-dark", TestLooks.LookFor(true) with
        {
            HighContrast = true,
            HcWindow = Color.FromArgb(255, 0, 0, 0),
            HcText = Color.FromArgb(255, 255, 255, 255),
            HcHighlight = Color.FromArgb(255, 0x1A, 0xEB, 0xFF),
            HcHighlightText = Color.FromArgb(255, 0, 0, 0),
        }));
        return looks;
    }

    private static readonly Argb DarkCard = new(255, 0x2B, 0x2B, 0x2B);
    private static readonly Argb LightCard = new(255, 0xFB, 0xFB, 0xFB);
    private static readonly DXGI_RGBA White = new(1, 1, 1, 1);
    private static readonly DXGI_RGBA Green = new(0.25f, 0.68f, 0.35f, 1);

    private static double Reads(DXGI_RGBA ink, Argb surface) => ToneRules.Contrast(GraphBackdrop.Seen(ink, 1, surface), surface);

    /// <summary>
    /// The rule: a graph shows under words at its most where they read on it, gives way where they would not — as far as
    /// leaves them 4.5:1, or what they read at bare where that is less — and stays where it only helps them.
    /// </summary>
    [Fact]
    public void AGraphGivesWayWhereItsWordsWouldNotRead()
    {
        // White on Karpo's dark card over a green chart: far over 4.5:1 at the most a graph shows.
        Assert.Equal(GraphBackdrop.UnderWords, GraphBackdrop.Under([DarkCard], [Green], [White]));

        // A grey that reads at 6:1 bare, over a white graph: the graph fainter, as far as leaves it 4.5:1 and no further.
        var grey = new DXGI_RGBA(0.66f, 0.66f, 0.66f, 1);
        Assert.InRange(Reads(grey, DarkCard), 5.5, 6.4);
        var under = GraphBackdrop.Under([DarkCard], [White], [grey]);
        Assert.InRange(under, 0.01f, GraphBackdrop.UnderWords - 0.01f);
        Assert.True(GraphBackdrop.Least([DarkCard], [White], [grey], under) >= 0);
        Assert.True(GraphBackdrop.Least([DarkCard], [White], [grey], under + 0.02f) < 0);
        Assert.True(Reads(grey, GraphBackdrop.Seen(White, under, DarkCard)) >= ToneRules.TextContrast);

        // Words under 4.5:1 on the ground bare are not taken further: no graph under them.
        var faint = new DXGI_RGBA(0.45f, 0.45f, 0.45f, 1);
        Assert.True(Reads(faint, DarkCard) < ToneRules.TextContrast);
        Assert.Equal(0f, GraphBackdrop.Under([DarkCard], [White], [faint]));

        // A graph that only helps them (black under white words) stays, whatever they read at.
        Assert.Equal(GraphBackdrop.UnderWords, GraphBackdrop.Under([DarkCard], [new DXGI_RGBA(0, 0, 0, 1)], [faint]));

        // Every ground counts: fine on the dark card, not on a mid grey beside it.
        Assert.True(GraphBackdrop.Under([DarkCard, new Argb(255, 0x70, 0x70, 0x70)], [White], [White]) < GraphBackdrop.UnderWords);

        // The fade's stops hold what was asked of them.
        (float, float)[] words = [(0, 40)];
        Assert.Equal(0.1f, GraphBackdrop.Alpha(20, words, 10, 0.1f), 4);
        Assert.Equal(1f, GraphBackdrop.Alpha(60, words, 10, 0.1f), 4);
        Assert.Equal(0f, GraphBackdrop.Alpha(20, words, 10, 0f), 4);
    }

    /// <summary>
    /// A colour written over its own graph: as it is where it reads there, else towards white on a dark ground and black on
    /// a light one, the least that reads at 4.5:1 on the ground and on every shade of the graph under it; its hue kept.
    /// </summary>
    [Fact]
    public void AColourOverItsOwnGraphIsMadeToRead()
    {
        foreach (var (ground, dark) in new[] { (DarkCard, true), (LightCard, false) })
        {
            var read = GraphBackdrop.Readable(Green, [ground], [Green], GraphBackdrop.UnderWords, dark);
            Assert.True(Reads(Green, GraphBackdrop.Seen(Green, GraphBackdrop.UnderWords, ground)) < ToneRules.TextContrast, "green on its green tint read already");
            for (var shade = 0f; shade <= GraphBackdrop.UnderWords + 0.001f; shade += 0.01f)
            {
                Assert.True(Reads(read, GraphBackdrop.Seen(Green, shade, ground)) >= ToneRules.TextContrast, $"{(dark ? "dark" : "light")}: {Reads(read, GraphBackdrop.Seen(Green, shade, ground)):0.00} at {shade:0.00}");
            }
            // Still a green: its green the most of it, lighter on dark and darker on light.
            Assert.True(read.g > read.r && read.g > read.b);
            Assert.True(dark ? read.g > Green.g : read.g < Green.g);
        }
        // White on the dark card reads over anything faint: as it is.
        Assert.Equal(White, GraphBackdrop.Readable(White, [DarkCard], [Green], GraphBackdrop.UnderWords, dark: true));
    }

    /// <summary>What a ticker draws in <paramref name="look"/> for a share that moved <paramref name="direction"/>: its chart's inks and how much of them under the words, and its words' inks.</summary>
    private static (float Under, DXGI_RGBA[] Graph, DXGI_RGBA Quiet, DXGI_RGBA Figure, DXGI_RGBA Change) Ticker(Look look, int direction, bool stale, MarketChartStyle chart)
    {
        var ink = new IslandInk(look);
        var reading = new MarketReading { State = MarketShows.Ready, Symbol = "MSFT", Direction = direction, Stale = stale, Chart = chart };
        var moved = stale ? ink.Secondary : MarketChart.Moved(direction, look, ink);
        var (under, change) = MarketChart.Over(reading, look, moved, [ink.Text, ink.Secondary], GraphBackdrop.Grounds(look), look.Dark);
        DXGI_RGBA[] graph = chart == MarketChartStyle.Candles && MarketChart.Coloured(reading, look) ? [MarketChart.Moved(1, look, ink), MarketChart.Moved(-1, look, ink)] : [moved];
        return (under, graph, ink.Secondary, stale ? ink.Secondary : ink.Text, change);
    }

    /// <summary>
    /// In every look — each palette, dark and light, Windows' own, high contrast — a share's ticker, up, down, flat and
    /// stale, over a line and over candles: the name, the price and the change each read at 4.5:1 on every shade of the
    /// chart under them, on every ground the look's text stands on — or, an ink of the look's own that reads at less on the
    /// ground bare, at no less than there. The change's green and red always at 4.5:1 where the look's text is. And in
    /// Karpo's own look and Windows' the chart keeps the strength it had (§24).
    /// </summary>
    [Fact]
    public void EveryWordOfAShareReadsOverItsChartInEveryLook()
    {
        List<string> wrong = [];
        List<string> table = [];
        foreach (var (name, look) in Looks())
        {
            var grounds = GraphBackdrop.Grounds(look);
            foreach (var chart in new[] { MarketChartStyle.Area, MarketChartStyle.Candles })
            {
                foreach (var (direction, stale) in new[] { (1, false), (-1, false), (0, false), (1, true) })
                {
                    var (under, graph, quiet, figure, change) = Ticker(look, direction, stale, chart);
                    var where = $"{name}, {chart}, {(stale ? "stale" : direction > 0 ? "up" : direction < 0 ? "down" : "flat")}";
                    var least = new[] { double.MaxValue, double.MaxValue, double.MaxValue };
                    foreach (var ground in grounds)
                    {
                        var text = Reads(new IslandInk(look).Text, ground);
                        foreach (var behind in graph)
                        {
                            for (var shade = 0; shade <= 16; shade++)
                            {
                                var surface = GraphBackdrop.Seen(behind, under * shade / 16, ground);
                                foreach (var (ink, at) in new[] { (quiet, 0), (figure, 1), (change, 2) })
                                {
                                    var reads = Reads(ink, surface);
                                    least[at] = Math.Min(least[at], reads);
                                    // The look's own inks: 4.5:1, or what they read at bare. The move's colour: 4.5:1 wherever the
                                    // look's text reads at that itself.
                                    var coloured = at == 2 && direction != 0 && !stale && !look.HighContrast;
                                    var needed = coloured && text >= GraphBackdrop.Reads ? ToneRules.TextContrast : Math.Min(ToneRules.TextContrast, Reads(ink, ground));
                                    if (reads < needed - 0.005)
                                    {
                                        wrong.Add($"{where}: {(at == 0 ? "the name" : at == 1 ? "the price" : "the change")} reads at {reads:0.00} of {needed:0.00} on #{surface.R:X2}{surface.G:X2}{surface.B:X2} (the chart at {under * shade / 16:0.000})");
                                    }
                                }
                            }
                        }
                    }
                    table.Add(string.Create(CultureInfo.InvariantCulture, $"{where,-40} on {string.Join(" ", grounds.Select(ground => $"#{ground.R:X2}{ground.G:X2}{ground.B:X2}")),-24} chart {under:0.00}  name {least[0]:0.00}  price {least[1]:0.00}  change {least[2]:0.00} #{(int)MathF.Round(change.r * 255):X2}{(int)MathF.Round(change.g * 255):X2}{(int)MathF.Round(change.b * 255):X2}"));
                    if (name.StartsWith("windows-", StringComparison.Ordinal) || name.StartsWith(LookPalettes.KarpoId + "-", StringComparison.Ordinal))
                    {
                        Assert.True(under == GraphBackdrop.UnderWords, $"{where}: the chart at {under} under its words");
                        Assert.True(least.Min() >= ToneRules.TextContrast, $"{where}: {least.Min():0.00}");
                    }
                }
            }
        }
        if (Environment.GetEnvironmentVariable("KARPO_PNG_DIR") is { Length: > 0 } folder)
        {
            Directory.CreateDirectory(folder);
            File.WriteAllLines(Path.Combine(folder, "market-contrast.txt"), table);
        }
        Assert.True(wrong.Count == 0, $"{wrong.Count} wrong:\n{string.Join("\n", wrong.Take(30))}");
    }

    /// <summary>
    /// The same of a reading's graph (the processor's, the memory's …), which shares the fade: its accent under the look's
    /// text and quieter text, in every look, on the bar and in a list.
    /// </summary>
    [Fact]
    public void AReadingsGraphLeavesItsWordsReadableInEveryLook()
    {
        List<string> wrong = [];
        foreach (var (name, look) in Looks())
        {
            var ink = new IslandInk(look);
            // A folder's line, as the folder draws it: its look's Widgets in folders.
            var line = FolderFlyout.StyleFor(1, look.Flyout(), FlyoutTheme.Folder(look.Flyout()));
            (string Where, Argb[] Grounds, DXGI_RGBA Accent, DXGI_RGBA[] Words)[] places =
            [
                ("the bar", GraphBackdrop.Grounds(look), ink.Accent, [ink.Text, ink.Secondary]),
                ("a list", GraphBackdrop.Grounds(line), TilePaint.Accent(line), [line.Theme.Text, line.Theme.TextSecondary]),
            ];
            foreach (var (where, grounds, accent, words) in places)
            {
                var under = GraphBackdrop.Under(grounds, [accent], words);
                foreach (var ground in grounds)
                {
                    foreach (var word in words)
                    {
                        for (var shade = 0; shade <= 16; shade++)
                        {
                            var surface = GraphBackdrop.Seen(accent, under * shade / 16, ground);
                            if (Reads(word, surface) < Math.Min(ToneRules.TextContrast, Reads(word, ground)) - 0.005)
                            {
                                wrong.Add($"{name}, {where}: {Reads(word, surface):0.00} of {Math.Min(ToneRules.TextContrast, Reads(word, ground)):0.00} (the graph at {under * shade / 16:0.000})");
                            }
                        }
                    }
                }
            }
        }
        Assert.True(wrong.Count == 0, $"{wrong.Count} wrong:\n{string.Join("\n", wrong.Take(30))}");
    }

    /// <summary>A day of each share the pictures show: one up, one down.</summary>
    private static Dictionary<string, string> Answers() => new()
    {
        ["MSFT"] = MarketOffscreenTests.Answer("MSFT", "Microsoft Corporation", "USD", 523.00, 0.36, 521.12, wander: 3),
        ["NESN.SW"] = MarketOffscreenTests.Answer("NESN.SW", "Nestlé S.A.", "CHF", 81.24, -1.42, 82.41, wander: 0.6),
    };

    /// <summary>The pixels of <paramref name="bitmap"/>, opaque ones as they are: BGRA, a row after another.</summary>
    private static Argb[] Pixels(IWICBitmap* bitmap, int width, int height)
    {
        IWICBitmapLock* locked = null;
        try
        {
            var all = new WICRect { X = 0, Y = 0, Width = width, Height = height };
            ComUtil.Check(bitmap->Lock(&all, (uint)WICBitmapLockFlags.WICBitmapLockRead, &locked));
            uint stride = 0;
            ComUtil.Check(locked->GetStride(&stride));
            uint size = 0;
            byte* data = null;
            ComUtil.Check(locked->GetDataPointer(&size, &data));
            var pixels = new Argb[width * height];
            for (var y = 0; y < height; y++)
            {
                for (var x = 0; x < width; x++)
                {
                    var at = data + (y * stride) + (x * 4);
                    pixels[(y * width) + x] = new Argb(at[3], at[2], at[1], at[0]);
                }
            }
            return pixels;
        }
        finally
        {
            ComUtil.Release(ref locked);
        }
    }

    /// <summary>
    /// On the pixels: a share that rose and one that fell on a bar of 48 DIP, across it and down it, at 100 and 150 %, in
    /// every look, on each ground the look's text stands on. Each word the face draws, in the ink it draws it in, reads at
    /// 4.5:1 — the look's own inks at no less than on the ground bare where that is less — on every pixel of the chart
    /// under its box, the chart as the face drew it. The sheets: a row a look, the two shares across and down.
    /// </summary>
    [UiFact]
    public void AShareOnTheBarReadsOnThePixelsOfItsChart()
    {
        List<string> wrong = [];
        foreach (var (scale, size) in new[] { (1f, "100"), (1.5f, "150") })
        {
            foreach (var dark in new[] { true, false })
            {
                OnStaThread(gfx =>
                {
                    var store = MarketOffscreenTests.Settled(Answers());
                    FolderIsland[] shares =
                    [
                        MarketFitTests.Folder(gfx, store, "contrast-up", new MarketOptions { Symbol = "MSFT", Range = MarketRange.Day }),
                        MarketFitTests.Folder(gfx, store, "contrast-down", new MarketOptions { Symbol = "NESN.SW", Range = MarketRange.Day }),
                    ];
                    try
                    {
                        Assert.All(shares, share => Assert.True(share.MarketReading() is { Ready: true, Day.Count: >= 2 }));
                        Assert.Equal((1, -1), (shares[0].MarketReading().Direction, shares[1].MarketReading().Direction));
                        var looks = Looks().Where(each => each.Look.Dark == dark).ToList();
                        var gap = MathF.Round(12 * scale);
                        var cells = looks.Select(each =>
                        {
                            var across = new IslandStyle(scale, false, 48 * scale, 24 * scale, each.Look);
                            var down = new IslandStyle(scale, true, 48 * scale, 24 * scale, each.Look);
                            return (each.Name, each.Look, Faces: new[] { across, down }.SelectMany(style => shares.Select(share => (Share: share, Style: style, Size: share.CellSize(0, style)))).ToList());
                        }).ToList();
                        var sheetWidth = gap + cells.Max(row => row.Faces.Sum(face => face.Size.Width + gap));
                        var sheetHeight = gap + cells.Sum(row => row.Faces.Max(face => face.Size.Height) + gap);
                        Bitmap(sheetWidth, sheetHeight, dc =>
                        {
                            var y = gap;
                            foreach (var (_, look, faces) in cells)
                            {
                                var ground = GraphBackdrop.Grounds(look)[^1];
                                var tall = faces.Max(face => face.Size.Height);
                                PopupPaint.Fill(dc, PopupPaint.Rect(0, y - (gap / 2), sheetWidth, tall + gap), 0, new DXGI_RGBA(ground.R / 255f, ground.G / 255f, ground.B / 255f, 1));
                                var x = gap;
                                foreach (var (share, style, (w, h)) in faces)
                                {
                                    Shifted(dc, x, y, () => share.PaintCell(dc, 0, style, w, h));
                                    x += w + gap;
                                }
                                y += tall + gap;
                            }
                        }, bitmap => Save(bitmap, Path.Combine(Pictures, $"market-contrast-{(dark ? "dark" : "light")}-{size}.png")));

                        foreach (var (name, look, faces) in cells)
                        {
                            foreach (var (share, style, (w, h)) in faces)
                            {
                                var where = $"{name}, {share.MarketReading().Symbol} {(style.Vertical ? "down" : "across")} a bar at {size}";
                                foreach (var ground in GraphBackdrop.Grounds(look))
                                {
                                    // The face on the ground with its words left out: the chart as it draws it under them, and each
                                    // word's box and ink.
                                    List<(D2D_RECT_F Box, DXGI_RGBA Ink)> words = [];
                                    Argb[] pixels = [];
                                    var (wide, tall) = ((int)MathF.Ceiling(w), (int)MathF.Ceiling(h));
                                    PaintWatch.Watching = (box, what, ink) =>
                                    {
                                        if (what == Painted.Shape)
                                        {
                                            return ink;
                                        }
                                        words.Add((box, ink));
                                        return default;
                                    };
                                    try
                                    {
                                        Bitmap(w, h, dc =>
                                        {
                                            PopupPaint.Fill(dc, PopupPaint.Rect(0, 0, w, h), 0, new DXGI_RGBA(ground.R / 255f, ground.G / 255f, ground.B / 255f, 1));
                                            share.PaintCell(dc, 0, style, w, h);
                                        }, bitmap => pixels = Pixels(bitmap, wide, tall));
                                    }
                                    finally
                                    {
                                        PaintWatch.Watching = null;
                                    }
                                    if (words.Count != 3)
                                    {
                                        wrong.Add($"{where}: {words.Count} words drawn where a name, a price and a change are three");
                                        continue;
                                    }
                                    if (!look.HighContrast && pixels.All(pixel => pixel == ground))
                                    {
                                        // No chart to weigh: only where the look's own text leaves it next to none (market-contrast.txt says where).
                                        Assert.True(Ticker(look, share.MarketReading().Direction, false, MarketChartStyle.Area).Under < 0.1f, $"{where}: no chart drawn");
                                    }
                                    var text = Reads(new IslandInk(look).Text, ground);
                                    // What a pixel's rounding takes: the rule's own allowance for it.
                                    var rounding = GraphBackdrop.Reads - ToneRules.TextContrast;
                                    for (var at = 0; at < words.Count; at++)
                                    {
                                        var (box, ink) = words[at];
                                        // The last word is the change, in the move's colour. An ink of the look's own that reads at less than
                                        // 4.5:1 on the ground bare: at no less than there, to a pixel's rounding.
                                        var needed = at == 2 && !look.HighContrast && text >= GraphBackdrop.Reads ? ToneRules.TextContrast : Math.Min(ToneRules.TextContrast, Reads(ink, ground) - rounding);
                                        var least = double.MaxValue;
                                        for (var y = Math.Max(0, (int)box.top); y < Math.Min(tall, (int)MathF.Ceiling(box.bottom)); y++)
                                        {
                                            for (var x = Math.Max(0, (int)box.left); x < Math.Min(wide, (int)MathF.Ceiling(box.right)); x++)
                                            {
                                                least = Math.Min(least, Reads(ink, pixels[(y * wide) + x]));
                                            }
                                        }
                                        if (least < needed - 0.005)
                                        {
                                            wrong.Add($"{where} on #{ground.R:X2}{ground.G:X2}{ground.B:X2}: word {at} reads at {least:0.00} of {needed:0.00}");
                                        }
                                    }
                                }
                            }
                        }
                    }
                    finally
                    {
                        foreach (var share in shares)
                        {
                            share.Dispose();
                        }
                    }
                });
            }
        }
        Assert.True(wrong.Count == 0, $"{wrong.Count} wrong:\n{string.Join("\n", wrong.Take(30))}");
    }
}
