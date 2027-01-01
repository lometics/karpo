// §670, §682: the settings panel's dropdowns, each opening in its own card, toggle as WinUI's expanders do. The person,
// 2026-11-07: "the toggleing with dropdowns should properly work as well."
//
//  - A click on the open one shuts it and does nothing else: never shut and opened again.
//  - A click on another opens that one, in the one click, the first standing as it stood.
//  - A click elsewhere on the panel does what it does: a toggle toggles, an entry shows its page, Add its own.
//  - F4, Alt+Down, Alt+Up, Space and Enter on it open and shut it (§689).
//
// Asked of the real dock, Karpo.exe --stage on a desktop of its own, driven as the mouse drives it on the person's
// screen (PanelPopupPlaceTests.Probe.Press): the hook hears the press, then the press and its release come.

using Karpo.Core;
using Karpo.Dock;
using Karpo.Tests.Islands;
using TerraFX.Interop.Windows;
using Xunit.Abstractions;
using static Karpo.Tests.Present.PanelPopupPlaceTests;

namespace Karpo.Tests.Present;

public sealed class PanelPopupToggleTests(ITestOutputHelper output)
{
    /// <summary>A dropdown clicked open, clicked again: it shuts, and stays shut — never open again after.</summary>
    [UiFact]
    public void ADropdownClickedAgainClosesIt() => Drive(output, Edge.Bottom, null, probe =>
    {
        probe.Open();
        probe.Unfold(PanelHitKind.Head, Language);
        Shuts(probe, "language", () => probe.Press(probe.Seek(PanelHitKind.Head, Language).Center));
        // And once more: a toggle twice is the same as once.
        probe.Unfold(PanelHitKind.Head, Language);
        Shuts(probe, "language-again", () => probe.Press(probe.Seek(PanelHitKind.Head, Language).Center));
    });

    /// <summary>§670: one dropdown open, another clicked: it opens in its own card in the one click, the first standing open as it stood, no popup.</summary>
    [UiFact]
    public void AnotherDropdownClickedOpensItsOwnInOneClick() => Drive(output, Edge.Bottom, null, probe =>
    {
        probe.Open();
        probe.Nav(PanelPage.Appearance);
        var mode = "Appearance/" + S.SettingsAppearanceMode;
        probe.Unfold(PanelHitKind.Head, mode);
        probe.Unfold(PanelHitKind.Head, Palette);
        if (probe.Picker(mode).Count == 0)
        {
            probe.Wrong("Palette opened shut Mode");
        }
        if (probe.Menus().Count > 0)
        {
            probe.Wrong("a popup opened with them");
        }
    });

    /// <summary>
    /// A dropdown open, a click elsewhere on the panel: the toggle under it toggles (the config changes) in the one click, the
    /// dropdown standing; an entry shows its page, and the page left finds its dropdown open again; its own entry closes the flyout.
    /// </summary>
    [UiFact]
    public void AClickElsewhereDoesWhatItDoes() => Drive(output, Edge.Bottom, null, probe =>
    {
        probe.Open();

        // A toggle: it toggles. §549: the Taskbar page's (the Karpo page's one toggle, Start with Windows, would write
        // Windows' Run key), a dropdown of its open.
        probe.Nav(PanelPage.Taskbar);
        var toggle = probe.InSight(PanelHitKind.Toggle, "Taskbar/").FirstOrDefault()?.Key[(PanelHitKind.Toggle.ToString().Length + 1)..];
        Assert.True(toggle is not null, "no toggle of the Taskbar page's is in sight");
        string? dropdown = null;
        foreach (var head in probe.InSight(PanelHitKind.Head, "Taskbar/").Select(spot => spot.Key[(PanelHitKind.Head.ToString().Length + 1)..]))
        {
            probe.Click(probe.Seek(PanelHitKind.Head, head).Center);
            if (probe.Picker(head).Count > 0)
            {
                dropdown = head;
                break;
            }
            probe.Click(probe.Seek(PanelHitKind.Head, head).Center);
        }
        Assert.True(dropdown is not null, "no dropdown of the Taskbar page's opened");
        var before = probe.ConfigText();
        probe.Press(probe.Seek(PanelHitKind.Toggle, toggle!).Center);
        var until = Environment.TickCount64 + 5000;
        while (probe.ConfigText() == before && Environment.TickCount64 < until)
        {
            probe.Pump(100);
        }
        if (probe.ConfigText() == before)
        {
            probe.Wrong($"toggle: {toggle} clicked with a dropdown open did not toggle");
        }
        if (probe.Picker(dropdown!).Count == 0)
        {
            probe.Wrong($"toggle: {toggle} clicked shut {dropdown}");
        }

        // An entry: its page, in the one click; back, Language stands open.
        probe.Nav(PanelPage.Karpo);
        probe.Unfold(PanelHitKind.Head, Language);
        probe.Click(probe.Spot(PanelHitKind.Nav, nameof(PanelPage.Appearance)).Center);
        if (probe.PageShown() != nameof(PanelPage.Appearance))
        {
            probe.Wrong($"entry: the panel shows {probe.PageShown()}, not Appearance");
        }
        probe.Click(probe.Spot(PanelHitKind.Nav, nameof(PanelPage.Karpo)).Center);
        if (probe.Picker(Language).Count == 0)
        {
            probe.Wrong("entry: back on its page Language stands shut");
        }

        // §575: its entry again: the flyout closes.
        probe.Press(probe.Spot(PanelHitKind.Nav, nameof(PanelPage.Karpo)).Center);
        probe.Pump(800);
        if (probe.PageShown() is { } still)
        {
            probe.Wrong($"entry: the flyout still stands open on {still}");
        }
    });

    /// <summary>§575: the edit bar's Add: its page, clicked again closed; from a dropdown open to it in one click.</summary>
    [UiFact]
    public void TheHeadersAddTogglesItsListToo() => Drive(output, Edge.Bottom, null, probe =>
    {
        probe.Open();
        var add = probe.Spot(PanelHitKind.Add);
        void Pressed(string name, string? shows)
        {
            probe.Press(add.Center);
            probe.Pump(800);
            if (probe.PageShown() != shows)
            {
                probe.Wrong($"{name}: Add shows {probe.PageShown() ?? "nothing"}, not {shows ?? "nothing"}");
            }
        }
        // §575: a flyout of the edit bar's, in the Karpo flyout's place; Add again closes it.
        Pressed("add", nameof(PanelPage.Add));
        Pressed("add-again", null);
        probe.Nav(PanelPage.Karpo);
        probe.Pump(800);
        probe.Unfold(PanelHitKind.Head, Language);
        Pressed("from-language", nameof(PanelPage.Add));
        Pressed("from-language-again", null);
    });

    /// <summary>§689: the keys, as a ComboBox's: a dropdown clicked has them; F4, Alt+Down, Alt+Up, Space and Enter each shut it open and open it shut.</summary>
    [UiFact]
    public void ItsKeysOpenAndCloseIt() => Drive(output, Edge.Bottom, null, probe =>
    {
        probe.Open();
        probe.Unfold(PanelHitKind.Head, Language);
        var open = true;
        foreach (var (name, key, alt) in new[] { ("f4", VK.VK_F4, false), ("f4-again", VK.VK_F4, false), ("alt-up", VK.VK_UP, true), ("alt-down", VK.VK_DOWN, true), ("space", VK.VK_SPACE, false), ("enter", VK.VK_RETURN, false) })
        {
            open = !open;
            probe.Key(probe.Deck(), key, alt);
            if (!probe.WaitPicker(Language, open))
            {
                probe.Wrong($"{name}: Language is {(open ? "not open" : "open still")}");
                break;
            }
        }
    });

    /// <summary><paramref name="act"/> with Language open, watched: it shuts and never opens again (o open, c shut).</summary>
    private static void Shuts(Probe probe, string name, Action act)
    {
        var states = probe.Watch(act, () => probe.Picker(Language).Count > 0);
        var closedAt = states.IndexOf('c');
        if (closedAt < 0)
        {
            probe.Wrong($"{name}: clicked, it is open still: {states}");
        }
        else if (states.IndexOf('o', closedAt) >= 0)
        {
            probe.Wrong($"{name}: clicked, it shut and opened again: {states}");
        }
    }

    private const string Palette = "Appearance/Palette";
}
