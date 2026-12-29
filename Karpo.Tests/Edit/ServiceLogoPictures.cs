// §807: the services' logos as Karpo draws them, dark and light, at 100 % and 150 %, to KARPO_PNG_DIR:
//
//  - service-logos-accounts-<look>-<scale>.png: ⚙ › Accounts, every account shut: a Microsoft, a Google and a mail server's,
//    then the ways to add one, the two servers' with the services set up there at their ends;
//  - service-logos-from-<look>-<scale>.png: a contacts widget's page, Show from open: three accounts' lines, each its logo in
//    its icon's place, the server's none (a mail widget's, which has its inboxes' colours there: MailPickPictures).
//
// Needs Direct2D and a window station: KARPO_UI_TESTS=1.

using Karpo.Dock;
using Karpo.Tests.Islands;
using Karpo.Tests.Menus;
using TheDock = Karpo.Dock.Dock;

namespace Karpo.Tests.Edit;

public sealed unsafe class ServiceLogoPictures
{
    /// <summary>⚙ › Accounts with one account of each service and a server's.</summary>
    internal static PanelPageView Accounts()
    {
        var services = MenuCorpus.Services();
        var accounts = services.Accounts! with
        {
            All = [.. services.Accounts!.All.Take(1), new OptionAccount("g", "ann@gmail.com", OptionAccountKind.Google) { Name = "Ann Smith" }, .. services.Accounts!.All.Skip(1)],
        };
        return PanelRows.Page(PanelPage.Accounts, S.SettingsNavAccounts, PanelRows.GlyphOf(PanelPage.Accounts),
            TheDock.SettingsItems(MenuCorpus.Fresh(), services with { Accounts = accounts }, [], page: KarpoPage.Accounts));
    }

    private static PanelPageView From(OptionPlace place)
    {
        static SourcePart Part(string address, string name, ServiceMark? service) =>
            new(WidgetSources.Key(address, "contacts:default"), "Contacts", name) { GroupDetail = name == address ? null : address, GroupService = service };
        var devices = new OptionDevices
        {
            Parts =
            [
                Part("ann@outlook.com", "Ann Smith", new ServiceMark(ServiceLogo.Of(OptionAccountKind.Microsoft)!, S.SettingsAccountsMicrosoftHeader)),
                Part("ann@gmail.com", "ann@gmail.com", new ServiceMark(ServiceLogo.Of(OptionAccountKind.Google)!, S.SettingsAccountsGoogleHeader)),
                Part("ann@example.com", "Home server", null),
            ],
        };
        var line = ListKind.Contacts.New();
        List<FlyoutItem> items = [.. TheDock.WidgetRowsFor(line), .. OptionMenu.Settings(line, [], devices, place, FolderSide.Face, roomCells: LineHeight.Most, pictures: MenuPictures.Of)];
        return PanelGroups.Page(PanelPage.Widget, IslandEdits.Kind(line), line.Info?.Glyph ?? "", items,
            header: PanelRows.HeaderOf([(line.Info?.Glyph ?? "", IslandEdits.Kind(line))], PanelRows.PlaceOf(LayoutType.Taskbar, true)));
    }

    [UiFact]
    public void ServiceLogoSheets()
    {
        WindowShots.OnHiddenDesktop("service-logos", (gfx, instance) =>
        {
            foreach (var dark in new[] { true, false })
            {
                foreach (var scale in new[] { 1f, 1.5f })
                {
                    var look = AddListPictures.LookFor(dark) with { Animations = false };
                    var room = new EditDeckRoom(new RectI(0, 0, (int)(1280 * scale), (int)(900 * scale)), 0, (int)(48 * scale));
                    void Shot(PanelPageView page, PanelPage at, string? land, string name)
                    {
                        using var deck = new EditDeck(gfx, instance, 0);
                        deck.Show(gfx, look, scale, room, EditDeckState.Plain, new SettingsContent([page]), at);
                        if (land is not null)
                        {
                            deck.Land(at, land, light: false);
                        }
                        WindowShots.Settle();
                        Assert.True(WindowShots.Save(deck.FlyoutHwnd, $"service-logos-{name}-{(dark ? "dark" : "light")}-{(int)(scale * 100)}.png"), "the panel came back blank");
                    }
                    Shot(Accounts(), PanelPage.Accounts, null, "accounts");
                    var from = From(new OptionPlace(MenuCorpus.Fresh(), Dark: dark));
                    Shot(from, PanelPage.Widget, PanelRows.All(from.Rows).Single(row => row.Text == S.DockMenuShowFromTitle).Key, "from");
                }
            }
        });
    }
}
