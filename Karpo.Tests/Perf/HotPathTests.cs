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
    /// §NEW-P4: a cell laid out is measured twice in a rebuild — for the layout (Measure) and for its surface (Layers) —
    /// where it was three times; and a tick that changed nothing of its length measures it once, where it was once and
    /// once more for every cell drawn again. The surface is the one it had, of the size it was laid out at.
    /// </summary>
    [UiFact]
    public void ACellIsMeasuredOnceForEachAskingAndOnceForATick() =>
        Offscreen.OnStaThread(gfx =>
        {
            using var island = new Still(gfx);
            var style = Style();
            _ = Rebuild(island, style);
            _ = Rebuild(island, style);

            var before = island.Allots;
            _ = Rebuild(island, style);
            Assert.Equal(2, island.Allots - before);

            var (surface, painted) = (island.Surface(0, style), island.Painted);
            before = island.Allots;
            Assert.False(island.Tick(gfx));
            Assert.Equal(1, island.Allots - before);
            Assert.Equal(painted + 1, island.Painted);
            Assert.Same(surface, island.Surface(0, style));
            var size = island.CellSize(0, style);
            Assert.Equal((size.Width, size.Height), (island.PaintedAt.Width, island.PaintedAt.Height));
            Assert.Equal((size.Width, size.Height), (surface.Size.Width, surface.Size.Height));

            // A length that changed is still noticed, by the one measuring: the dock is told to lay the bar out again.
            island.Long = 200;
            before = island.Allots;
            Assert.True(island.Tick(gfx));
            Assert.Equal(1, island.Allots - before);
        });

    /// <summary>
    /// §NEW-P5: a cell drawn as itself makes nothing of its own — "one delegate for every paint, so a redraw allocates
    /// nothing" (CellIsland). The closure of the greyed drawing (§247) was made at every drawing, the whole style in it,
    /// whether the widget was greyed or not.
    /// </summary>
    [UiFact]
    public void ACellDrawnAsItselfMakesNothing() =>
        Offscreen.OnStaThread(gfx =>
        {
            using var island = new Still(gfx);
            var style = Style();
            var (made, painted) = (0L, 0);
            Offscreen.Bitmap(48, 48, dc =>
            {
                island.PaintBar(dc, 0, style, 48, 48);
                painted = island.Painted;
                var before = GC.GetAllocatedBytesForCurrentThread();
                for (var again = 0; again < 200; again++)
                {
                    island.PaintBar(dc, 0, style, 48, 48);
                }
                made = GC.GetAllocatedBytesForCurrentThread() - before;
            }, _ => { });
            Assert.Equal(painted + 200, island.Painted);
            Assert.True(made < 200 * 32, $"{made} bytes made by 200 drawings");
        });

    /// <summary>
    /// §NEW-P3: a face's own description is looked up by its id every time anything asks what the face is
    /// (<see cref="FolderFace.Info"/>) — several times a face at every reading and drawing. It walked the list of every
    /// face, a closure, a delegate and an enumerator made for the walk; now it is one look in a table, and makes nothing.
    /// </summary>
    [Fact]
    public void AFaceIsFoundByItsIdAndNothingIsMadeForIt()
    {
        foreach (var face in FolderFaces.All)
        {
            Assert.Same(face, FolderFaces.Find(face.Id));
            Assert.Same(face, FolderFaces.Of(face.Id));
        }
        Assert.Equal(FolderFaces.All.Count, FolderFaces.All.Select(face => face.Id).Distinct(StringComparer.Ordinal).Count());
        Assert.Null(FolderFaces.Find(null));
        Assert.Null(FolderFaces.Find(""));
        Assert.Null(FolderFaces.Find("no such face"));
        // An id is its own spelling: no other case finds it.
        Assert.Null(FolderFaces.Find(FolderFaces.Clock.Id.ToUpperInvariant()));
        Assert.Same(FolderFaces.Icon, FolderFaces.Of("no such face"));
        Assert.Same(FolderFaces.Icon, FolderFaces.Of(null));

        string[] ids = [.. FolderFaces.All.Select(face => face.Id)];
        var found = 0;
        var before = GC.GetAllocatedBytesForCurrentThread();
        for (var round = 0; round < 100; round++)
        {
            foreach (var id in ids)
            {
                found += FolderFaces.Find(id) is null ? 0 : 1;
            }
        }
        var made = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.Equal(100 * ids.Length, found);
        Assert.True(made < 1024, $"{made} bytes made by {found} lookups");
    }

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
