// §NEW-K50: the one rule of a text box's Ctrl shortcuts (Karpo.Dock\KeyState.cs): Ctrl without Alt. AltGr is
// Ctrl+Alt to Windows and types a letter of its own (Polish ą on A, Czech @ on V); every text box of the dock
// reads its Ctrl through this rule. The keys are held through KeyState.Held, never the person's keyboard.

using Karpo.Dock;
using TerraFX.Interop.Windows;

namespace Karpo.Tests.Keys;

public sealed class ShortcutKeysTests
{
    [Theory]
    [InlineData(false, false, false)]
    [InlineData(true, false, true)]
    // AltGr, and Ctrl+Alt held by hand: a letter is coming, no shortcut.
    [InlineData(true, true, false)]
    // Alt alone is a menu's or the system's.
    [InlineData(false, true, false)]
    public void AShortcutIsCtrlWithoutAlt(bool control, bool alt, bool shortcut) =>
        Assert.Equal(shortcut, KeyState.Shortcut(control, alt));

    [Theory]
    [InlineData(new int[0], false)]
    [InlineData(new[] { VK.VK_CONTROL }, true)]
    [InlineData(new[] { VK.VK_CONTROL, VK.VK_SHIFT }, true)]
    [InlineData(new[] { VK.VK_CONTROL, VK.VK_MENU }, false)]
    [InlineData(new[] { VK.VK_MENU }, false)]
    public void TheKeysHeldAreReadByThatRule(int[] keys, bool shortcut)
    {
        var held = KeyState.Held;
        KeyState.Held = key => Array.IndexOf(keys, key) >= 0;
        try
        {
            Assert.Equal(shortcut, KeyState.ShortcutControl);
        }
        finally
        {
            KeyState.Held = held;
        }
    }

    /// <summary>The edit bar's boxes and a menu's field are one field (MenuTextField): AltGr+A leaves its words alone.</summary>
    [Fact]
    public void AltGrIsNoShortcutOfAMenusField()
    {
        var held = KeyState.Held;
        KeyState.Held = key => key is VK.VK_CONTROL or VK.VK_MENU;
        try
        {
            var field = new MenuTextField("Krak");
            Assert.Equal(FieldKey.None, field.Key('A', shift: false, KeyState.ShortcutControl, () => null, _ => { }));
            Assert.False(field.Editing.HasSelection);
        }
        finally
        {
            KeyState.Held = held;
        }
        KeyState.Held = key => key == VK.VK_CONTROL;
        try
        {
            var field = new MenuTextField("Krak");
            Assert.Equal(FieldKey.Moved, field.Key('A', shift: false, KeyState.ShortcutControl, () => null, _ => { }));
            Assert.True(field.Editing.HasSelection);
        }
        finally
        {
            KeyState.Held = held;
        }
    }
}
