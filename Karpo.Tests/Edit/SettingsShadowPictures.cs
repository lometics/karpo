// edit, §818 (the person, 2027-01-01: "remove the settings outline ... just add the shadow around the topbar and the setting
// pages"): the edit bar at a display's top and the Accounts page under it, at 150 %, over a picture of a desktop, to KARPO_PNG_DIR as
// settings-shadow-<dark|light|contrast>.png. A window's picture has no alpha: each is taken over white and over black, which
// gives what its shadow lets through, and that is measured too: dark at the panel's edge on every free side, gone at its end.
//
// Needs Direct2D and a window station: KARPO_UI_TESTS=1.

using System.Numerics;
using Karpo.Dock;
using Karpo.Tests.Islands;
using TerraFX.Interop.Windows;
using Windows.UI.Composition;
using Color = Windows.UI.Color;

namespace Karpo.Tests.Edit;

public sealed class SettingsShadowPictures
{
    /// <summary>A popup's box on the screen and its px, premultiplied with their own alpha.</summary>
    private sealed record Seen(RECT Box, float[] Bgra)
    {
        public int Width => Box.right - Box.left;

        /// <summary>How much of what is under it a px hides; none past the box.</summary>
        public float Alpha(int x, int y) => x < Box.left || x >= Box.right || y < Box.top || y >= Box.bottom ? 0 : Bgra[((((y - Box.top) * Width) + x - Box.left) * 4) + 3];

        /// <summary>A px's colour, as it is where nothing shows through it.</summary>
        public Color At(int x, int y)
        {
            var at = (((y - Box.top) * Width) + x - Box.left) * 4;
            return Color.FromArgb(255, (byte)(Bgra[at + 2] * 255), (byte)(Bgra[at + 1] * 255), (byte)(Bgra[at] * 255));
        }
    }

    private static Seen SeenThrough(FlyoutHost host, string file)
    {
        var tree = (ContainerVisual)host.Captured!;
        var ground = tree.Compositor.CreateSpriteVisual();
        ground.Size = new Vector2(8000, 8000);
        ground.Offset = new Vector3(-2000, -2000, 0);
        tree.Children.InsertAtBottom(ground);
        byte[] Over(byte shade)
        {
            ground.Brush = tree.Compositor.CreateColorBrush(Color.FromArgb(255, shade, shade, shade));
            WindowShots.Settle(200);
            byte[]? pixels = null;
            _ = WindowShots.Save(host.Hwnd, file, seen: (shown, _) => pixels = shown);
            return pixels!;
        }
        var (white, black) = (Over(255), Over(0));
        tree.Children.Remove(ground);
        var bgra = new float[white.Length];
        for (var at = 0; at < white.Length; at += 4)
        {
            (bgra[at], bgra[at + 1], bgra[at + 2]) = (black[at] / 255f, black[at + 1] / 255f, black[at + 2] / 255f);
            bgra[at + 3] = Math.Clamp(1 - ((white[at + 1] - black[at + 1]) / 255f), 0, 1);
        }
        return new Seen(WindowShots.Extent(host.Hwnd), bgra);
    }

    [UiFact]
    public void TheSettingsStandOnAShadowAllRoundAndHaveNoOutline()
    {
        WindowShots.OnHiddenDesktop("settings-shadow", (gfx, instance) =>
        {
            const float scale = 1.5f;
            var display = new RectI(0, 0, 2400, 1000);
            foreach (var (theme, look) in new[]
            {
                ("dark", AddListPictures.LookFor(true) with { Animations = false }),
                ("light", AddListPictures.LookFor(false) with { Animations = false }),
                ("contrast", EditDeckPlanTests.HighContrast),
            })
            {
                var file = $"settings-shadow-{theme}.png";
                using var deck = new EditDeck(gfx, instance, 0);
                deck.Show(gfx, look, scale, new EditDeckRoom(display, 0, BottomDepth: 72), SceneTreeTests.PictureState(), SettingsPanelTests.Content(dark: theme != "light"), PanelPage.Accounts);
                WindowShots.Settle(300);
                var (bar, page) = (SeenThrough(deck.Hosts.Bar, file), SeenThrough(deck.Hosts.Flyout, file));
                Picture(display, [bar, page], file);

                int Px(float dip) => (int)MathF.Round(dip * scale);
                var (barAt, pageAt) = (deck.PanelOnScreen, deck.FlyoutOnScreen);
                var (barY, pageY, pageX) = ((barAt.top + barAt.bottom) / 2, (pageAt.top + pageAt.bottom) / 2, (pageAt.left + pageAt.right) / 2);
                // Each side from its edge outward, the edge's own px first; how far down the shadow falls is that much more under the foot.
                var sides = new (string Name, Seen Of, Func<int, (int X, int Y)> At, int Falls)[]
                {
                    ("the bar's left", bar, d => (barAt.left - d, barY + Px(8)), 0),
                    ("the bar's right", bar, d => (barAt.right - 1 + d, barY + Px(8)), 0),
                    ("the bar's foot", bar, d => ((barAt.left + barAt.right) / 2, barAt.bottom - 1 + d), 8),
                    ("the page's left", page, d => (pageAt.left - d, pageY), 0),
                    ("the page's right", page, d => (pageAt.right - 1 + d, pageY), 0),
                    ("the page's foot", page, d => (pageX, pageAt.bottom - 1 + d), 8),
                };
                var tokens = FlyoutTheme.For(look);
                foreach (var (name, of, at, falls) in sides)
                {
                    var said = $"{theme}, {name}";
                    float Shade(float dip) => of.Alpha(at(Px(dip)).X, at(Px(dip)).Y);
                    if (theme == "contrast")
                    {
                        // No shadow, and the line that tells the panel from what is behind it.
                        Assert.True(Shade(1) == 0 && Shade(8) == 0, $"{said}: a shadow");
                        continue;
                    }
                    // (A card cut by the foot of a page that scrolls reaches it: beside the cards there.)
                    var edge = of.At(name == "the page's foot" ? pageAt.left + Px(12) : at(0).X, at(0).Y);
                    // The ground to the last px: no line of another colour.
                    Assert.True(Math.Abs(edge.R - tokens.Ground.R) <= 2 && Math.Abs(edge.G - tokens.Ground.G) <= 2 && Math.Abs(edge.B - tokens.Ground.B) <= 2, $"{said}: {edge} at its edge, not {tokens.Ground}");
                    // Themia's settings' shadow (LiquidGlass.LiftRings there): 42 or 18 % at the edge, gone over 32 DIP.
                    foreach (var d in new[] { 4f, 8f, 16f, 24f })
                    {
                        var themia = (theme == "dark" ? 0.42f : 0.18f) * MathF.Pow(1 - (d / 32), 2);
                        Assert.True(MathF.Abs(Shade(d + falls) - themia) <= 0.05f, $"{said}: {Shade(d + falls):0.000} {d} DIP out, not {themia:0.000}");
                    }
                    Assert.True(Shade(32 + falls + 1) <= 0.02f, $"{said}: not gone at its end");
                }
                if (theme == "contrast")
                {
                    Assert.Equal(tokens.Stroke, page.At(pageAt.left, pageY));
                    Assert.Equal(tokens.Stroke, bar.At((barAt.left + barAt.right) / 2, barAt.bottom - 1));
                }
            }
        });
    }

    /// <summary>The popups over a desktop's picture (a wash of blue, sand and green with light and dark in it).</summary>
    private static void Picture(RectI display, Seen[] popups, string file)
    {
        var (width, height) = (display.Width, display.Height);
        var canvas = new byte[width * height * 4];
        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                var t = (x + y) / (float)(width + height);
                var wave = 0.5f + (0.5f * MathF.Sin(x / 170f) * MathF.Cos(y / 130f));
                Vector3 colour = Vector3.Lerp(Vector3.Lerp(new(0.55f, 0.36f, 0.12f), new(0.24f, 0.54f, 0.88f), t), new(0.9f, 0.92f, 0.95f), wave * 0.5f);
                foreach (var popup in popups)
                {
                    if (x >= popup.Box.left && x < popup.Box.right && y >= popup.Box.top && y < popup.Box.bottom)
                    {
                        var from = (((y - popup.Box.top) * popup.Width) + x - popup.Box.left) * 4;
                        colour = new Vector3(popup.Bgra[from], popup.Bgra[from + 1], popup.Bgra[from + 2]) + (colour * (1 - popup.Bgra[from + 3]));
                    }
                }
                var to = ((y * width) + x) * 4;
                (canvas[to], canvas[to + 1], canvas[to + 2], canvas[to + 3]) = (Byte(colour.X), Byte(colour.Y), Byte(colour.Z), 255);
            }
        }
        WindowShots.WritePng(canvas, width, height, Path.Combine(Offscreen.Pictures, file));

        static byte Byte(float value) => (byte)Math.Clamp(MathF.Round(value * 255), 0, 255);
    }
}
