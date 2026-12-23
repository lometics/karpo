// keys: the open folder's keys where what they are on changes under them (docs\pending\keyboard-folder.md), held in
// the real folder on a hidden desktop, every key sent as the window gets it (FolderFlyout.Message):
//
//  - §NEW-K30: a stop that goes (a clipboard item deleted, "Clear all") leaves the keys on the stop that stands
//    there now, and the arrows walk on; one that moves (an item gone over it) takes the ring with it.
//  - §NEW-K31: a page opened by the keys has them on its first line, and Escape gives them back to the stop that
//    opened it.
//  - §NEW-K32: Karpo's search opened with the pointer and typed in opens its best match on Enter.
//
// Nothing here reaches this PC: a made-up clipboard, sample switches, a fake index whose launches are only noted.
// Needs Direct2D and a desktop: KARPO_UI_TESTS=1.

using Karpo.Core;
using Karpo.Dock;
using Karpo.Dock.QuickSettings.Services;
using Karpo.Dock.WinSearch;
using Karpo.Tests.Edit;
using Karpo.Tests.Islands;
using Karpo.Tests.Perf;
using Karpo.Tests.Searching;
using TerraFX.Interop.Windows;
using FakeClipboard = Karpo.Tests.Clipboard.ClipboardHistoryTests.FakeClipboard;
using Mods = Karpo.Dock.QuickSettings.Controls.Mods;

namespace Karpo.Tests.Folders;

[Collection(SamplerState.Collection)]
public sealed class FolderKeysTests
{
    /// <summary>
    /// §NEW-K30: the keys on a row's Delete, Enter: the row goes, and the keys are on the Delete standing there now —
    /// the next row's — where Left walks on to its pin. A row gone over the one the keys are on moves the ring up with
    /// it; "Clear all" taking every stop leaves the keys on the line, and the arrows throw nothing.
    /// </summary>
    [UiFact]
    public void AStopThatGoesLeavesTheKeysOnTheOneStandingThere()
    {
        WindowShots.OnHiddenDesktop("keys-stop-gone", (gfx, instance) =>
        {
            var (folder, store) = Clipboard(gfx, 4);
            using var flyout = new FolderFlyout(gfx, instance, 0);
            try
            {
                Show(flyout, gfx, folder);
                var line = (ClipboardLine)folder.Tiles[0].Island;
                FocusPart Stop(ClipboardLine.Spot spot, string item = "") =>
                    flyout.StopsOfLine(0).Single(stop => line.TargetOf(stop.Target) == new ClipboardLine.Target(spot, item));
                var ids = store.Items.Select(item => item.Id).ToList();

                // A row gone over the one the keys are on: they stay on its pin, and the ring goes up with it.
                var pin = Stop(ClipboardLine.Spot.Pin, ids[3]);
                flyout.KeysOnStop(0, pin.Target);
                var ringWas = flyout.KeyRingBox!.Value;
                store.Delete(store.Items[0]);
                _ = ((IIsland)folder).Refresh(gfx);
                var pinNow = Stop(ClipboardLine.Spot.Pin, ids[3]);
                Assert.True(pinNow.Box.top < pin.Box.top, "the row did not move up");
                Assert.Equal((0, pin.Target), flyout.KeyedOn);
                var ringNow = flyout.KeyRingBox!.Value;
                Assert.Equal(pin.Box.top - pinNow.Box.top, ringWas.top - ringNow.top, 1f);

                // Delete on the first row, Enter: the keys on the Delete that stands there now, the next row's.
                flyout.KeysOnStop(0, Stop(ClipboardLine.Spot.Delete, ids[1]).Target);
                var ring = flyout.KeyRingBox!.Value;
                _ = flyout.Message(WM.WM_KEYDOWN, (WPARAM)(nuint)VK.VK_RETURN, 0);
                Assert.DoesNotContain(store.Items, item => item.Id == ids[1]);
                Assert.Equal(new ClipboardLine.Target(ClipboardLine.Spot.Delete, ids[2]), line.TargetOf(flyout.KeyedOn.Target));
                var after = flyout.KeyRingBox!.Value;
                Assert.Equal((ring.left, ring.top, ring.right, ring.bottom), (after.left, after.top, after.right, after.bottom));
                Assert.True(flyout.FocusRingShows);
                // And the arrows walk on from it: Left to the row's pin.
                _ = flyout.Message(WM.WM_KEYDOWN, (WPARAM)(nuint)VK.VK_LEFT, 0);
                Assert.Equal(new ClipboardLine.Target(ClipboardLine.Spot.Pin, ids[2]), line.TargetOf(flyout.KeyedOn.Target));

                // "Clear all" takes every row and itself: the keys are on a stop that is there, or on the line.
                flyout.KeysOnStop(0, Stop(ClipboardLine.Spot.Clear).Target);
                _ = flyout.Message(WM.WM_KEYDOWN, (WPARAM)(nuint)VK.VK_RETURN, 0);
                Assert.Empty(store.Items);
                var (at, target) = flyout.KeyedOn;
                Assert.Equal(0, at);
                Assert.True(target == 0 || flyout.StopsOfLine(0).Any(stop => stop.Target == target), "the keys are on a stop that is gone");
                foreach (var key in new[] { VK.VK_DOWN, VK.VK_UP, VK.VK_LEFT, VK.VK_RIGHT })
                {
                    _ = flyout.Message(WM.WM_KEYDOWN, (WPARAM)(nuint)key, 0);
                    (at, target) = flyout.KeyedOn;
                    Assert.True(target == 0 || flyout.StopsOfLine(at).Any(stop => stop.Target == target), "the keys are on a stop that is gone");
                }
            }
            finally
            {
                flyout.Hide();
                folder.Dispose();
            }
        });
    }

    /// <summary>
    /// §NEW-K31: Enter on the Wi-Fi line's ">" opens its page with the keys on the page's first line, as a folder the
    /// keys open has them (TakeKeys) — not on the line that happens to have the number the Wi-Fi's had — and Escape
    /// gives them back to the ">" that opened it.
    /// </summary>
    [UiFact]
    public void APageOpenedByTheKeysHasThemOnItsFirstLine()
    {
        WindowShots.OnHiddenDesktop("keys-page-opened", (gfx, instance) =>
        {
            QuickSwitches.Source = which => new SampleSwitch(which.ToString(), on: true, switches: true);
            try
            {
                var holder = Presets.Folder(Presets.Find(Presets.QuickPanelId)!, new PresetMachine(HasBattery: true, FixedDrives: []));
                using var folder = new FolderIsland($"{ListFormPictures.Owner}/{holder.Id}", holder, gfx, new Config());
                using var flyout = new FolderFlyout(gfx, instance, 0);
                flyout.Show(gfx, ListFormPictures.LookFor(true) with { Animations = false }, 1f, new POINT { x = 1600, y = 1040 }, new RECT { left = 0, top = 0, right = 1920, bottom = 1040 }, Edge.Bottom, folder, FlyoutAlign.End);
                try
                {
                    var wifiAt = folder.Tiles.Select((tile, index) => (tile, index)).First(each => each.tile.Cell.Island.Kind == "wifiSwitch").index;
                    Assert.True(wifiAt > 1, "the Wi-Fi line is too near the top to tell its number from the page's first");
                    flyout.TakeKeys();
                    // The stop of the Wi-Fi line whose Enter opens the page: its ">".
                    var opener = 0;
                    foreach (var stop in flyout.StopsOfLine(wifiAt))
                    {
                        flyout.KeysOnStop(wifiAt, stop.Target);
                        _ = flyout.Message(WM.WM_KEYDOWN, (WPARAM)(nuint)VK.VK_RETURN, 0);
                        if (folder.Paged)
                        {
                            opener = stop.Target;
                            break;
                        }
                    }
                    Assert.True(folder.Paged, "no stop of the Wi-Fi line opened its page");
                    Assert.True(folder.Tiles.Count >= 2);

                    // On the page's first line, shown, as the keys opening a folder are.
                    var opened = flyout.KeyedOn;
                    Assert.True(flyout.Lit.Keyboard);
                    flyout.TakeKeys();
                    Assert.Equal(flyout.KeyedOn, opened);
                    Assert.Equal(0, opened.Line);

                    // Escape: back, the keys on the stop that opened the page.
                    _ = flyout.Message(WM.WM_KEYDOWN, (WPARAM)(nuint)VK.VK_ESCAPE, 0);
                    Assert.False(folder.Paged);
                    Assert.Equal((wifiAt, opener), flyout.KeyedOn);
                    Assert.True(flyout.Lit.Keyboard);
                }
                finally
                {
                    flyout.Hide();
                }
            }
            finally
            {
                QuickSwitches.Source = null;
            }
        });
    }

    /// <summary>
    /// §NEW-K32: Karpo's search opened with the pointer has its box typed in at once, the folder's keys on no line:
    /// typing puts them on the search's line, so Enter is the folder's click on it and opens the best match.
    /// </summary>
    [UiFact]
    public void SearchOpenedByThePointerOpensItsBestMatchOnEnter()
    {
        WindowShots.OnHiddenDesktop("keys-search-pointer", (gfx, instance) =>
        {
            var fakes = new WinSearchFakes();
            var launched = new List<(WinSearchAct Act, WinSearchHit Hit)>();
            WinSearchLine.Stand = () => fakes.Sources;
            WinSearchLine.HistoryStand = new WinSearchHistory();
            WinSearchLine.IconStand = WinSearchFakes.PictureIcons;
            WinSearchLine.Held = Mods.None;
            FolderIsland folder;
            try
            {
                var holder = Presets.Folder(Presets.Find(Presets.WinSearchId)!, new PresetMachine(HasBattery: false, FixedDrives: []));
                folder = new FolderIsland($"{ListFormPictures.Owner}/{holder.Id}", holder, gfx, new Config());
            }
            finally
            {
                WinSearchLine.Stand = null;
                WinSearchLine.HistoryStand = null;
                WinSearchLine.IconStand = null;
            }
            using var flyout = new FolderFlyout(gfx, instance, 0);
            try
            {
                // Opened by the pointer: nobody took the keys (TakeKeys), and they are on no line.
                Show(flyout, gfx, folder);
                fakes.Pump();
                var line = (WinSearchLine)folder.Tiles[0].Island;
                line.Launched = (act, hit) => launched.Add((act, hit));
                Assert.Equal((-1, 0), flyout.KeyedOn);
                foreach (var typed in "pa")
                {
                    _ = flyout.Message(WM.WM_CHAR, (WPARAM)(nuint)typed, 0);
                }
                fakes.Pump();
                Assert.Equal(0, flyout.KeyedOn.Line);
                // No ring for it: the caret says where the keys are.
                Assert.False(flyout.Lit.Keyboard);

                var enter = flyout.Message(WM.WM_KEYDOWN, (WPARAM)(nuint)VK.VK_RETURN, 0);
                Assert.Equal(FolderFlyoutAction.Forward, enter.Kind);
                Assert.Same(line, enter.Widget);
                // The dock's part, once the folder has gone: the best match opened.
                _ = line.OpenChosen();
                Assert.Equal(WinSearchAct.Open, Assert.Single(launched).Act);
            }
            finally
            {
                flyout.Hide();
                folder.Dispose();
                WinSearchLine.Held = null;
            }
        });
    }

    /// <summary>The folder shown at the bottom of a made-up screen, nothing animated.</summary>
    private static void Show(FolderFlyout flyout, Gfx gfx, FolderIsland folder) =>
        flyout.Show(gfx, ListFormPictures.LookFor(true) with { Animations = false }, 1f, new POINT { x = 1700, y = 1500 }, new RECT { right = 2400, bottom = 1500 }, Edge.Bottom, folder, FlyoutAlign.End);

    /// <summary>
    /// A folder of the clipboard's line over a made-up clipboard with Windows' history off, so Karpo keeps its own:
    /// <paramref name="count"/> texts copied, none pinned — every row with its Pin and its Delete, "Clear all" over them.
    /// </summary>
    private static (FolderIsland Folder, ClipboardStore Store) Clipboard(Gfx gfx, int count)
    {
        var fake = new FakeClipboard { HistoryEnabled = false };
        var store = new ClipboardStore(fake);
        store.Listen(true);
        for (var index = 1; index <= count; index++)
        {
            fake.Copy(new ClipSnapshot(ClipMarkers.None, $"Copied text {index}", null));
            store.Idle().GetAwaiter().GetResult();
        }
        store.Refresh();
        store.Idle().GetAwaiter().GetResult();
        store.Deliver();
        var holder = BarKind.FolderList.New();
        Assert.NotNull(Karpo.Core.Folders.Add(BarKind.FolderList, holder.Folder!, ListGutterTests.Made(ListKind.Clipboard)));
        ClipboardLine.Stand = store;
        FolderIsland folder;
        try
        {
            folder = new FolderIsland($"{ListFormPictures.Owner}/{holder.Id}", holder, gfx, new Config());
        }
        finally
        {
            ClipboardLine.Stand = null;
        }
        ListGutterTests.Before(folder);
        return (folder, store);
    }
}
