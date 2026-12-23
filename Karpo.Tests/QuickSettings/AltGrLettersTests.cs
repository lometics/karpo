// §NEW-K40: a letter typed with AltGr is not a shortcut. AltGr is Ctrl+Alt to Windows, and a Polish keyboard
// types ą with AltGr+A, ć with AltGr+C, ź with AltGr+X: a text field and the lines' text box took those for
// Ctrl+A, Ctrl+C and Ctrl+X, so the letter replaced everything typed, or cut it. The keys are held through
// KeyState.Held, never the person's keyboard, and nothing here is selected where a copy or a cut could reach the
// clipboard: Ctrl+V shares the others' rule and is left out, since its failing would read this PC's clipboard.

using Karpo.Dock;
using Karpo.Dock.QuickSettings.Controls;
using TerraFX.Interop.Windows;

namespace Karpo.Tests.QuickSettings;

public sealed class AltGrLettersTests
{
    private static readonly int[] AltGr = [VK.VK_CONTROL, VK.VK_MENU];
    private static readonly int[] Ctrl = [VK.VK_CONTROL];

    private static void Holding(int[] keys, Action body)
    {
        var held = KeyState.Held;
        KeyState.Held = key => Array.IndexOf(keys, key) >= 0;
        try
        {
            body();
        }
        finally
        {
            KeyState.Held = held;
        }
    }

    [Fact]
    public void AltGrLettersTypeInATextField()
    {
        var field = new TextField { Name = "Name" };
        foreach (var c in "Krak")
        {
            Assert.True(field.Character(c));
        }
        Holding(AltGr, () =>
        {
            // The key is not the field's shortcut; the letter it types comes after it and goes in at the caret.
            Assert.False(field.Key('A', Mods.Control));
            Assert.False(field.HasSelection);
            Assert.True(field.Character('ą'));
            Assert.Equal("Kraką", field.Text);
            Assert.False(field.Key('C', Mods.Control));
            Assert.False(field.Key('X', Mods.Control));
            Assert.Equal("Kraką", field.Text);
        });
        // Ctrl alone is still the shortcut.
        Holding(Ctrl, () =>
        {
            Assert.True(field.Key('A', Mods.Control));
            Assert.True(field.HasSelection);
            Assert.Equal("Kraką", field.Editing.SelectedText);
        });
    }

    [Fact]
    public void AltGrLettersTypeInALinesTextBox()
    {
        var editor = new InlineEditor(multiLine: false, 100);
        editor.Begin("Krak", selectAll: false);
        var style = default(TileStyle);
        Holding(AltGr, () =>
        {
            // Not the box's shortcut, as AltGr+E for € never was.
            Assert.False(editor.Key('A', shift: false, control: true, null!, 14, default, style, out var changed));
            Assert.False(changed);
            Assert.False(editor.Editing.HasSelection);
            Assert.True(editor.Char('ą'));
            Assert.Equal("Kraką", editor.Text);
            Assert.False(editor.Key('C', shift: false, control: true, null!, 14, default, style, out _));
            Assert.False(editor.Key('X', shift: false, control: true, null!, 14, default, style, out changed));
            Assert.False(changed);
            Assert.Equal("Kraką", editor.Text);
        });
        Holding(Ctrl, () =>
        {
            Assert.True(editor.Key('A', shift: false, control: true, null!, 14, default, style, out _));
            Assert.Equal("Kraką", editor.Editing.SelectedText);
        });
    }
}
