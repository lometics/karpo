// §526: the settings never wear the person's look (the person, 2026-11-07: "the settings should never take the style of the
// user, they should always take the style that we have for it"). Asked of the real dock, Karpo.exe --stage on a desktop of
// its own (PanelPopupPlaceTests.Drive): the panel open by a second start, and what the edit bar and its pages are drawn in
// (stage-edit.json's "DeckWorn": their tokens and their font) on the Karpo page and with a dropdown of the Appearance open
// in its card (§670: no popup of its own) set against the same with a plain config — the default layout dressed in
// everything odd changes none of it.

using Karpo.Core;
using Karpo.Dock;
using Karpo.Tests.Edit;
using Karpo.Tests.Islands;
using Xunit.Abstractions;

namespace Karpo.Tests.Present;

public sealed class SettingsWornTests(ITestOutputHelper output)
{
    [UiFact]
    public void TheSettingsWearWindowsOwnWhateverTheLayoutWears()
    {
        var plain = Worn(null);
        // The bar's ground light: a dark Windows' bar reads light, so its look's mode is not Windows' either.
        var odd = Worn(config => SettingsLookTests.Dress(config, dark: true));
        output.WriteLine($"plain: {string.Join(" | ", plain)}");
        output.WriteLine($"odd:   {string.Join(" | ", odd)}");
        Assert.Equal(plain, odd);
    }

    /// <summary>What the edit bar and two of its pages are drawn in, the stage's config as <paramref name="dress"/> has it.</summary>
    private List<string> Worn(Action<Config>? dress)
    {
        List<string> worn = [];
        PanelPopupPlaceTests.Drive(output, Edge.Bottom, null, probe =>
        {
            probe.Open();
            worn.Add("deck " + Said(probe, "DeckWorn"));
            probe.Nav(PanelPage.Appearance);
            probe.Tab(LookPart.Widgets);
            probe.Unfold(PanelHitKind.Head, "Appearance/" + PanelTabs.Mark + S.SettingsAppearanceStylesWidgets + "/" + S.SettingsAppearanceStylesFont);
            worn.Add("look " + Said(probe, "DeckWorn"));
        }, dress);
        return worn;
    }

    /// <summary>The words of the stage's entry <paramref name="hit"/>, there once.</summary>
    private static string Said(PanelPopupPlaceTests.Probe probe, string hit)
    {
        var until = Environment.TickCount64 + 5000;
        PanelPopupPlaceTests.Spot? found;
        while ((found = probe.Read("stage-edit.json").FirstOrDefault(spot => spot.Hit == hit)) is null && Environment.TickCount64 < until)
        {
            probe.Pump(100);
        }
        Assert.NotNull(found);
        return found.Key;
    }
}
