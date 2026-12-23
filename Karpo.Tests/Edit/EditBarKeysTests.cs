// The keys of the bar being edited where they used to go wrong (docs\pending\keyboard-settings.md):
//
//  - §NEW-K25: Space, Enter and the menu key wait while a widget follows the pointer;
//  - §NEW-K26: several widgets removed together hand the keys to a block that stays.

using Karpo.Dock;
using TheDock = Karpo.Dock.Dock;

namespace Karpo.Tests.Edit;

public sealed class EditBarKeysTests
{
    /// <summary>
    /// §NEW-K25: with a copy on the pointer the block with the keys is the copy itself (DockWindow.Follow), so the keys that
    /// press a block do nothing till it is put down — Enter does not place it, a click does (§7) —; every other key of edit
    /// mode's keeps its meaning (Escape calls it off, the arrows and Tab walk).
    /// </summary>
    [Fact]
    public void TheKeysThatPressABlockWaitWhileAWidgetFollowsThePointer()
    {
        Assert.All((EditKeyAct[])[EditKeyAct.Click, EditKeyAct.Open, EditKeyAct.Menu], act => Assert.True(EditKeys.WaitsWhileFollowing(act)));
        Assert.All(Enum.GetValues<EditKeyAct>().Except([EditKeyAct.Click, EditKeyAct.Open, EditKeyAct.Menu]), act => Assert.False(EditKeys.WaitsWhileFollowing(act)));
        // As the keymap reads them: Space, Enter, the menu key, Shift+F10.
        foreach (var (key, shift) in new[] { (TerraFX.Interop.Windows.VK.VK_SPACE, false), (TerraFX.Interop.Windows.VK.VK_RETURN, false), (TerraFX.Interop.Windows.VK.VK_APPS, false), (TerraFX.Interop.Windows.VK.VK_F10, true) })
        {
            Assert.True(EditKeys.WaitsWhileFollowing(EditKeys.Of(key, control: false, shift, repeat: false).Act), $"{key}");
        }
        Assert.False(EditKeys.WaitsWhileFollowing(EditKeys.Of(TerraFX.Interop.Windows.VK.VK_ESCAPE, false, false, false).Act));
    }

    /// <summary>
    /// §NEW-K26: the keys on a block going with others go to the nearest block that stays — the next along the bar, else the
    /// nearest before. Told of them one at a time the last two of a bar handed the keys to each other, and they were on nothing
    /// once both were gone.
    /// </summary>
    [Theory]
    // One alone: its neighbour after, the one before at the bar's end, none where it was the only one.
    [InlineData("a b c d", "b", "b", "c")]
    [InlineData("a b c d", "d", "d", "c")]
    [InlineData("a", "a", "a", null)]
    // The last two together, the keys on either: the one before them (it was: on the other of the two, gone with it).
    [InlineData("a b c d", "c", "c d", "b")]
    [InlineData("a b c d", "d", "c d", "b")]
    // A run in the middle: the one after it; with a gap, the nearest that stays after it.
    [InlineData("a b c d e", "b", "b c", "d")]
    [InlineData("a b c d e", "b", "b c e", "d")]
    [InlineData("a b c d e", "c", "a c d e", "b")]
    // All of them: none. One that stays keeps them. One not on this bar: none.
    [InlineData("a b c", "b", "a b c", null)]
    [InlineData("a b c", "b", "a c", "b")]
    [InlineData("a b c", "x", "x", null)]
    // Keys are told apart as the file tells them: whatever their case.
    [InlineData("a B c", "b", "b C", "a")]
    public void SeveralRemovedHandTheKeysToABlockThatStays(string order, string focus, string removed, string? expected) =>
        Assert.Equal(expected, TheDock.FocusAfter(order.Split(' '), focus, removed.Split(' ')));
}
