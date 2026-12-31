// §813: "the minimum size of a karpo widget on the taskbar should be the same width as height. it can be
// wider but not narrower".

using Karpo.Core;
using Karpo.Dock;
using TerraFX.Interop.Windows;

namespace Karpo.Tests.Sizing;

public sealed class SquareLeastTests
{
    private static Layout Bar(uint dpi, int height, Edge edge, int icons, bool chevron)
    {
        var config = new Config { Height = height };
        List<PartSpec> specs =
        [
            new(Config.IslandKey(null, "tray"), BarKind.Tray),
            new(Config.IslandKey(null, "showdesktop"), BarKind.ShowDesktop),
            new(Config.IslandKey(null, "start"), BarKind.Start),
            new(Config.IslandKey(null, "taskview"), BarKind.TaskView),
        ];
        return Layout.ForTests(dpi, new RECT { left = 0, top = 0, right = 3840, bottom = 2160 }, edge, config, specs, Layout.CellPx(dpi, config), tray: icons, trayOverflow: chevron);
    }

    private static float Along(Layout layout, RectF rect) => layout.Vertical ? rect.Height : rect.Width;

    private static float Start(Layout layout, RectF rect) => layout.Vertical ? rect.Y : rect.X;

    [Theory]
    [InlineData(1, false)]
    [InlineData(0, true)]
    [InlineData(1, true)]
    [InlineData(5, true)]
    public void NoPartIsNarrowerThanTheBarsCellIsHigh(int icons, bool chevron)
    {
        foreach (var dpi in new uint[] { 96, 144, 192 })
        {
            foreach (var height in new[] { 28, 32, 48, 64, 96 })
            {
                foreach (var edge in new[] { Edge.Bottom, Edge.Left })
                {
                    var layout = Bar(dpi, height, edge, icons, chevron);
                    for (var part = 0; part < layout.Specs.Count; part++)
                    {
                        Assert.True(layout.PartAt(part).Width >= layout.CellSide - 0.01f, $"{layout.Specs[part].Kind}, {height} DIP, {dpi} dpi, {edge}: {layout.PartAt(part).Width} of {layout.CellSide}");
                    }
                }
            }
        }
    }

    /// <summary>A lone icon or chevron stands in the middle of its square, and all of the square is its own to click.</summary>
    [Theory]
    [InlineData(1, false)]
    [InlineData(0, true)]
    public void ALoneTrayCellStandsInTheSquaresMiddle(int icons, bool chevron)
    {
        var layout = Bar(96, 48, Edge.Bottom, icons, chevron);
        var hit = chevron ? Hit.TrayOverflow : Hit.Tray(0);
        var cell = layout.ItemRect(hit);
        var block = layout.PartAt(0);
        Assert.Equal(layout.TrayStep, Along(layout, cell), 0.01f);
        Assert.InRange(MathF.Abs(Start(layout, cell) + (Along(layout, cell) / 2f) - (block.Left + (block.Width / 2f))), 0f, 1f);
        foreach (var at in new[] { 1f, block.Width / 2f, block.Width - 2f })
        {
            Assert.Equal(hit.Kind, layout.HitTest((int)(block.Left + at), (int)(cell.Y + (cell.Height / 2f)))?.Kind);
        }
    }

    /// <summary>An icon carried from the overflow onto a tray that is its chevron alone lands beside it, before and after the block grows.</summary>
    [Fact]
    public void ADropBesideALoneChevronIsShown()
    {
        var layout = Bar(96, 48, Edge.Bottom, 0, chevron: true);
        var chevron = layout.ItemRect(Hit.TrayOverflow);
        POINT At(float x) => new() { x = layout.X + (int)x, y = layout.Y + (int)(chevron.Y + (chevron.Height / 2f)) };
        Assert.Equal(TrayArea.Overflow, TrayDrags.OnLayout(layout, At(chevron.X + (chevron.Width / 2f)), 0, 2)?.Area);
        Assert.Equal(TrayArea.Overflow, TrayDrags.OnLayout(layout, At(layout.PartAt(0).Left + 1f), 0, 2)?.Area);
        Assert.Equal(TrayArea.Shown, TrayDrags.OnLayout(layout, At(chevron.Right + 3f), 0, 2)?.Area);
    }
}
