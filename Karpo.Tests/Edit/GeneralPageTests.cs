// edit, §614 (the person, 2026-11-09: "the edit bar should not show karpo as entry but General as entry"): the edit bar's
// first entry, its page's title and every link that leads there say "General", Windows Settings' word, in every language;
// the gear stays its glyph. §815: three tabs, General, Karpo Pro and About.

using Karpo.Dock;

namespace Karpo.Tests.Edit;

public sealed class GeneralPageTests
{
    [Fact]
    public void TheFirstEntryAndItsPageAreGeneral()
    {
        var content = SettingsPanelTests.Content();
        var page = content.Of(PanelPage.Karpo)!;
        Assert.Equal((S.SettingsGeneralHeader, S.SettingsGeneralHeader, OptionGlyphs.Settings), (page.Side, page.Title, page.Glyph));
        Assert.Equal("General", S.SettingsGeneralHeader);
        // §815: its tabs, as the Appearance page's parts are.
        var strip = Assert.Single(page.Rows);
        Assert.Equal(PanelRowKind.Tabs, strip.Kind);
        Assert.Equal(["General", "Karpo Pro", "About"], strip.Rows.Select(row => row.Text));
    }

    /// <summary>
    /// §815 (the person, 2027-01-01: "add the data import and export and reset", "add the uninstall as well"): the settings one row,
    /// its four buttons side by side at its end, 8 apart and none over its words, the file's place an icon; each says what it does
    /// in full in its tooltip. Narrow, all of them their icons.
    /// </summary>
    [Fact]
    public void TheSettingsRowHasItsButtonsSideBySide()
    {
        const float scale = 1.5f;
        var content = SettingsPanelTests.Content();
        var key = "Karpo/@" + S.SettingsGeneralHeader + "/" + S.SettingsSectionsData + "/" + S.DockEditSettings;
        var layout = new PanelLayout(new SettingsPanelTests.Words(), scale, new PanelInput(0, content, PanelPage.Karpo), PanelLayout.SizeOf(scale, 4000));
        var line = layout.LineOf(key)!;
        var buttons = layout.Controls(line);
        Assert.Equal([S.DockWidgetMenuOpenFileLocation, S.SettingsAboutImportConfirm, S.SettingsAboutExportButton, S.SettingsAboutResetButton], line.Row.Buttons.Select(row => row.Text));
        Assert.Equal(line.Row.Buttons.Select(row => row.Key), buttons.OrderBy(each => each.Rect.X).Select(each => each.Hit.Key));
        var placed = buttons.Select(each => each.Rect).OrderBy(rect => rect.X).ToList();
        Assert.All(placed.Zip(placed.Skip(1)), pair => Assert.Equal(8 * scale, pair.Second.X - pair.First.Right, 1));
        Assert.Equal(32 * scale, placed[0].Width, 1);
        Assert.True(layout.NameX(line) + layout.NameRoom(line) <= placed[0].X);
        Assert.Equal([S.DockWidgetMenuOpenFileLocation, S.SettingsAboutImportHeader, S.SettingsAboutExportHeader, S.SettingsAboutResetAllHeader], buttons.OrderBy(each => each.Rect.X).Select(each => layout.TipOf(each.Hit)));
    }

    /// <summary>A widget's link to the public holidays says it leads to General: "General › Public holidays", and so does a screen reader.</summary>
    [Fact]
    public void ALinkThereSaysGeneral()
    {
        Assert.Equal(S.DockMenuLinkOpens(S.CoreHolidaysName, S.SettingsGeneralHeader), OptionLinks.Opens(OptionLink.Holidays));
        Assert.Equal(S.SettingsGeneralHeader + PanelRows.Separator + S.CoreHolidaysName,
            PanelRows.LeadOf(OptionMenu.LinkItem(OptionLinks.Row(OptionLink.Holidays, OptionSlot.Subject), 1)));
    }
}
