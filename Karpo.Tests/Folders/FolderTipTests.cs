// A folder's tooltip and the press (§NEW-I3): the tip of a part goes as a button goes down on it and stays away
// while the pointer stays there, as Windows' tooltips do; it came back 400 ms after every click, over the arrow
// someone was stepping the months with. Needs a window station: KARPO_UI_TESTS=1.

using Karpo.Dock;
using Karpo.Tests.Islands;
using TerraFX.Interop.Windows;

namespace Karpo.Tests.Folders;

public sealed unsafe class FolderTipTests
{
    /// <summary>The folder's tip timer (FolderFlyout.Tips.cs): sent by hand, the pointer has rested.</summary>
    private const nuint TipTimer = 2;

    [UiFact]
    public void ATipStaysAwayAfterAPressUntilThePointerHasBeenElsewhere() =>
        FolderRepaintTests.WithTheCalendarOpen("folder-tip-press", (flyout, folder) =>
        {
            var month = folder.Tiles.Select(tile => tile.Island).ToList().FindIndex(island => island is MonthTile);
            var on = flyout.LineOnScreen(month);
            LPARAM Client(POINT screen)
            {
                Assert.True(TerraFX.Interop.Windows.Windows.ScreenToClient(flyout.Hwnd, &screen));
                return (LPARAM)(nint)((screen.y << 16) | (screen.x & 0xFFFF));
            }
            string? RestedAt(POINT at)
            {
                _ = flyout.Message(WM.WM_MOUSEMOVE, 0, Client(at));
                _ = flyout.Message(WM.WM_TIMER, (WPARAM)TipTimer, 0);
                return flyout.TipShown;
            }
            // The arrow to the next month, where a screen reader finds it, and a day at the line's foot, elsewhere.
            static UiaNode? Named(UiaNode node, string name) =>
                node.Name == name ? node : node.Children.Select(child => Named(child, name)).FirstOrDefault(found => found is not null);
            var button = Named(flyout.UiaTreeNow().Root, S.WidgetMonthNext)!.Bounds;
            var arrow = new POINT { x = (button.left + button.right) / 2, y = (button.top + button.bottom) / 2 };
            var elsewhere = new POINT { x = (on.left + on.right) / 2, y = on.bottom - 12 };
            Assert.Equal(S.WidgetMonthNext, RestedAt(arrow));

            _ = flyout.Message(WM.WM_LBUTTONDOWN, 1, Client(arrow));
            Assert.Null(flyout.TipShown);
            Assert.Null(RestedAt(arrow));
            _ = flyout.Message(WM.WM_LBUTTONUP, 0, Client(arrow));
            // The month stepped under a pointer that has not moved: the arrow is where it was, and says nothing yet.
            Assert.Equal(on, flyout.LineOnScreen(month));
            Assert.Null(RestedAt(arrow));

            // Elsewhere and back, it says it again.
            Assert.NotEqual(S.WidgetMonthNext, RestedAt(elsewhere));
            Assert.Equal(S.WidgetMonthNext, RestedAt(arrow));
        });
}
