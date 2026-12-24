// perf: what the bar's own hot paths make and measure, counted (docs\pending\performance.md, §NEW-P1 to §NEW-P5).
//
// A rebuild and a tick are what the dock does all day: a window opened, a tray icon's new picture, a second gone by.
// Each test here holds one thing found there that was done again and again for the same answer. They count — the
// bytes made on the thread, how often a thing was worked out — and never read a clock: a timing fails on a busy
// machine, a count does not.

using Karpo.Core;
using Karpo.Dock;
using Karpo.Tests.Islands;
using TerraFX.Interop.DirectX;

namespace Karpo.Tests.Perf;

public sealed unsafe class HotPathTests
{
    private static IslandStyle Style()
    {
        var bar = new Config { Height = 48 };
        return new IslandStyle(1f, false, Layout.CellPx(96, bar), Layout.IconPx(96, bar), Edit.AddListPictures.LookFor(dark: true));
    }

    /// <summary>What Dock.Rebuild does to one widget on one bar; the bytes its end (Rebuilt) made on this thread.</summary>
    private static long Rebuild(CellIsland island, IslandStyle style)
    {
        island.Rebuilding();
        _ = island.Measure(style);
        _ = island.Layers(0, style);
        var before = GC.GetAllocatedBytesForCurrentThread();
        island.Rebuilt();
        return GC.GetAllocatedBytesForCurrentThread() - before;
    }

    /// <summary>
    /// §NEW-P1: a rebuild that asked for every style the widget keeps — every rebuild but one in another look, at another
    /// height or on another display — makes nothing as it ends. It made a list, an iterator and a boxed enumerator of the
    /// styles each time, 1.6 KB a widget.
    /// </summary>
    [UiFact]
    public void ARebuildThatAskedForEveryStyleMakesNothingAsItEnds() =>
        Offscreen.OnStaThread(gfx =>
        {
            using var island = new Still(gfx);
            var style = Style();
            // The first draws it; the second has every collection its end goes through made.
            _ = Rebuild(island, style);
            _ = Rebuild(island, style);
            // The end still asks whether the one style kept was asked for, and a style is 880 bytes of colours: comparing
            // two can box on a runtime that has not yet optimized it. So what one such asking makes is taken off.
            HashSet<IslandStyle> asked = [style];
            var (made, asking, found) = (0L, 0L, 0);
            for (var again = 0; again < 50; again++)
            {
                made += Rebuild(island, style);
                var before = GC.GetAllocatedBytesForCurrentThread();
                found += asked.Contains(style) ? 1 : 0;
                asking += GC.GetAllocatedBytesForCurrentThread() - before;
            }
            Assert.Equal(50, found);
            Assert.True(made <= asking + 50 * 64, $"{made} bytes made by the ends of 50 rebuilds, {asking} by 50 askings");
            // And a style no longer asked for is still set aside, and taken back when it is asked for again: the same surface.
            var light = style with { Look = Edit.AddListPictures.LookFor(dark: false) };
            var dark = island.Surface(0, style);
            _ = Rebuild(island, light);
            Assert.NotSame(dark, island.Surface(0, light));
            _ = Rebuild(island, style);
            Assert.Same(dark, island.Surface(0, style));
        });

    /// <summary>
    /// §NEW-P2: whether the Snipping Tool is installed is asked at every drawing of a bar that has its button, and
    /// answered from the names of the packages, read at most every few seconds. Every name was cut into its parts again
    /// for every asking; now a family's answer is worked out once for each reading. Reads the names of this person's
    /// packages, as the bar does, and writes nothing.
    /// </summary>
    [Fact]
    public void AFamilysVersionIsWorkedOutOnceForEachReadingOfThePackages()
    {
        var first = WindowsButtons.Version(WindowsButtons.SnippingFamily);
        var before = WindowsButtons.VersionsWorkedOut;
        for (var again = 0; again < 500; again++)
        {
            Assert.Equal(first, WindowsButtons.Version(WindowsButtons.SnippingFamily));
        }
        // Not none: the names are read again every few seconds, and these askings may cross a reading or two.
        Assert.InRange(WindowsButtons.VersionsWorkedOut - before, 0, 2);
        // And it is what the names say.
        Assert.Equal(first is not null, WindowsButtons.Installed(WindowsButtons.SnippingFamily));
    }

    /// <summary>A bar widget of one cell, <see cref="Long"/> px long, that draws nothing and counts its drawings.</summary>
    private sealed class Still(Gfx gfx) : CellIsland("test/still", Line(), gfx)
    {
        public float Long { get; set; } = 80;

        public int Painted { get; private set; }

        public (float Width, float Height) PaintedAt { get; private set; }

        public override int IntervalMs => 1000;

        protected override int Count => 1;

        // A stand-in has nothing to set up: its own drawing, never "Set up in Settings".
        internal override SetupNeed? Unset => null;

        private static CellItem Line()
        {
            var line = ListKind.Markets.New();
            line.Id = "still";
            return line;
        }

        public override void Configure(WidgetItem island, Config config)
        {
        }

        public override string? Tooltip(int index) => null;

        public override IslandAction Click(int index) => default;

        protected override bool Sample(bool everything) => false;

        protected override float Length(int index, in IslandStyle style) => Long;

        internal override void PaintCell(ID2D1DeviceContext* dc, int index, in IslandStyle style, float width, float height)
        {
            Painted++;
            PaintedAt = (width, height);
        }
    }
}
