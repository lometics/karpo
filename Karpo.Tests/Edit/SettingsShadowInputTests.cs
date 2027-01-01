// edit, §819: the shadow round the edit bar and its pages takes no pointer. Windows is asked what is under every point of their two
// windows' boxes, over edit mode's dim, as the mouse is sent (WindowFromPoint, which asks WM_NCHITTEST as a click, the wheel and
// hover do). And on a small display with bars at its sides the edit bar still stands clear of them.
//
// The first needs Direct2D and a window station: KARPO_UI_TESTS=1.

using Karpo.Core;
using Karpo.Dock;
using Karpo.Tests.Islands;
using TerraFX.Interop.Windows;
using Xunit.Abstractions;
using static TerraFX.Interop.Windows.Windows;

namespace Karpo.Tests.Edit;

public sealed unsafe class SettingsShadowInputTests(ITestOutputHelper output)
{
    [UiFact]
    public void TheShadowLetsThePointerThrough()
    {
        WindowShots.OnHiddenDesktop("shadow-input", (gfx, instance) =>
        {
            Karpo.Tests.Signals.PreviewToolbarTests.Register(Preview.ClassName, instance);
            const float scale = 1.5f;
            var display = new RectI(0, 0, 1900, 1000);
            var failures = new List<string>();
            foreach (var (name, room) in new[]
            {
                ("melted into the top", new EditDeckRoom(display, 0, BottomDepth: 72)),
                ("under a bar at the top", new EditDeckRoom(display, 72, BottomDepth: 72)),
                ("at the bottom", new EditDeckRoom(display, 72)),
            })
            {
                using var shade = new EditShade(gfx, instance, 0);
                using var deck = new EditDeck(gfx, instance, 0);
                shade.Show(display, dimmed: true, default);
                deck.Show(gfx, AddListPictures.LookFor(true) with { Animations = false }, scale, room, SceneTreeTests.PictureState(), SettingsPanelTests.Content(), PanelPage.Accounts);
                WindowShots.Settle(300);
                foreach (var over in new[] { "page", "bar" })
                {
                    // Whichever of the two stands over the other.
                    Surfaces.Front(over == "page" ? deck.FlyoutHwnd : deck.Hwnd);
                    WindowShots.Settle(300);
                    var (bar, page) = (deck.PanelOnScreen, deck.FlyoutOnScreen);
                    Assert.True(page.right > page.left, "no page");
                    var beak = Assert.NotNull(deck.FlyoutBeak);
                    var tip = new POINT
                    {
                        x = page.left + (int)beak.Tip,
                        y = beak.Side == Edge.Top ? page.top - (int)(beak.Tall / 2) : page.bottom + (int)(beak.Tall / 2),
                    };
                    var wrong = new Dictionary<string, int>();
                    void Ask(string what, HWND wanted, POINT at)
                    {
                        var got = WindowFromPoint(at);
                        if (got != wanted)
                        {
                            var key = $"{name}, the {over} on top: {what} goes to {(got == deck.Hwnd ? "the bar" : got == deck.FlyoutHwnd ? "the page" : got == shade.Hwnd ? "the dim" : "another window")}";
                            wrong[key] = wrong.GetValueOrDefault(key) + 1;
                        }
                    }
                    Ask("the beak", deck.FlyoutHwnd, tip);
                    for (var y = display.Top; y < display.Bottom; y += 3)
                    {
                        for (var x = display.Left; x < display.Right; x += 3)
                        {
                            var at = new POINT { x = x, y = y };
                            if (Inside(bar, at))
                            {
                                Ask("the bar", deck.Hwnd, at);
                            }
                            else if (Inside(page, at))
                            {
                                Ask("the page", deck.FlyoutHwnd, at);
                            }
                            else if (Math.Abs(x - tip.x) > beak.Tall * 2 || y < Math.Min(bar.bottom, page.bottom) || y > Math.Max(bar.top, page.top))
                            {
                                Ask("the shadow", shade.Hwnd, at);
                            }
                        }
                    }
                    failures.AddRange(wrong.Select(each => $"{each.Key} ({each.Value} points)"));
                }
            }
            Assert.True(failures.Count == 0, string.Join('\n', failures));
        });
    }

    private static bool Inside(RECT box, POINT at) => at.x >= box.left && at.x < box.right && at.y >= box.top && at.y < box.bottom;

    /// <summary>Small displays (in DIP, as they are scaled), a taskbar 48 or a wide one 120 DIP at one side or both: the edit bar is over neither and on the display.</summary>
    [UiFact]
    public void OnASmallDisplayTheEditBarIsClearOfTheBarsAtItsSides()
    {
        WindowShots.OnHiddenDesktop("shadow-small", (gfx, _) =>
        {
            var failures = new List<string>();
            foreach (var (width, height) in new[] { (1024, 768), (1097, 617), (1280, 720), (1366, 768) })
            {
                foreach (var (left, right) in new[] { (48, 0), (0, 48), (48, 48), (120, 0), (120, 120) })
                {
                    foreach (var scale in new[] { 1f, 1.5f })
                    {
                        int Px(float dip) => (int)MathF.Round(dip * scale);
                        var display = new RectI(0, 0, Px(width), Px(height));
                        var room = new EditDeckRoom(display, 0, 0, Px(left), Px(right));
                        var at = EditDeck.PanelFor(gfx, AddListPictures.LookFor(true), scale, room, SceneTreeTests.PictureState(), SettingsPanelTests.Content(widget: true));
                        var said = $"{width} x {height} at {scale}, bars {left} and {right}: {(at.left / scale) - left:0} and {width - right - (at.right / scale):0} DIP free, {(at.right - at.left) / scale:0} wide";
                        output.WriteLine(said);
                        if (at.left < Px(left) || at.right > display.Right - Px(right))
                        {
                            failures.Add(said);
                        }
                    }
                }
            }
            Assert.True(failures.Count == 0, string.Join('\n', failures));
        });
    }
}
