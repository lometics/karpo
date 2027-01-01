// §670, §682: a dropdown of the settings panel — a choice's list, a colour's picker, a search over its finds — opens in its own
// card: its picker under its line, inside the page, the page scrolled till it is in sight; no popup of its own (§521 to
// §675 one under its box). And the add page under the edit bar (§531, §593, §810).
//
// Asked of the real dock, Karpo.exe --stage on a desktop of its own (InputReachesTheBarsTests.StageDock), driven as the
// mouse drives it (MenuToggleTests): the panel open by a second start, a dropdown pressed, and its picker's cells on the
// screen (stage-edit.json's "Deck" Act spots keyed "…/#picker") set against its line's and the page's. On a page as it opens,
// scrolled, with the panel opening up from an edit bar at the display's foot, and on a second display at another scale.

using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using Karpo.Core;
using Karpo.Dock;
using Karpo.Tests.Edit;
using Karpo.Tests.Islands;
using TerraFX.Interop.Windows;
using Xunit.Abstractions;
using static TerraFX.Interop.Windows.Windows;

namespace Karpo.Tests.Present;

public sealed unsafe class PanelPopupPlaceTests(ITestOutputHelper output)
{
    private static readonly string General = "Karpo/@" + S.SettingsGeneralHeader + "/";

    /// <summary>The Karpo page's Language: its search over the languages.</summary>
    internal static readonly string Language = General + S.SettingsLanguageSection;

    private static readonly string WidgetsTab = "Appearance/" + PanelTabs.Mark + S.SettingsAppearanceStylesWidgets + "/";

    private static readonly string Font = WidgetsTab + S.SettingsAppearanceStylesFont;

    private static readonly string Background = WidgetsTab + S.SettingsAppearanceCustomBackgroundHeader;

    /// <summary>
    /// The edit bar at the display's top (the bar at its bottom), the panel opening down: Language's search and finds under its
    /// line; Appearance's Palette, and under its Taskbar widgets tab the Font, the page scrolled to it.
    /// </summary>
    [UiFact]
    public void ADropdownOpensInItsCard() => Drive(Edge.Bottom, null, probe =>
    {
        probe.Open();
        probe.Check("language", PanelHitKind.Head, Language);
        probe.Nav(PanelPage.Appearance);
        probe.Check("palette", PanelHitKind.Head, "Appearance/Palette");
        probe.Tab(LookPart.Widgets);
        probe.Check("font", PanelHitKind.Head, Font);
    });

    /// <summary>The bar along the display's top: the edit bar at its foot, the panel opening up from it; its dropdowns open in their cards the same.</summary>
    [UiFact]
    public void ADropdownOpensInItsCardWithThePanelOpeningUp() => Drive(Edge.Top, null, probe =>
    {
        probe.Open();
        Assert.True(probe.PanelOpensUp(), "the panel does not open up from an edit bar at the display's foot");
        probe.Check("up-language", PanelHitKind.Head, Language);
        probe.Nav(PanelPage.Appearance);
        probe.Tab(LookPart.Widgets);
        probe.Check("up-font", PanelHitKind.Head, Font);
    });

    /// <summary>Two displays, 150 % and 100 %: the second display's panel, its dropdown in its card in that display's px.</summary>
    [UiFact]
    public void ADropdownOpensInItsCardOnASecondDisplayAtAnotherScale() =>
        Drive(Edge.Bottom, "-2560,0,2560,1440,144;0,0,1920,1080,96", probe =>
        {
            // Edit mode, then the second display's Karpo entry: its flyout opens there.
            probe.Open();
            probe.Click(probe.Spot(PanelHitKind.Nav, nameof(PanelPage.Karpo), onRight: true).Center);
            probe.Pump(1200);
            Assert.True(probe.Read("stage-edit.json").First(spot => spot.Hit == "Page").Rect.left >= 0, "the Karpo page is not on the second display");
            probe.Check("second-language", PanelHitKind.Head, Language);
            });

    /// <summary>§670: a colour's picker — its swatches, §523's mixer, its hex box — in its card under its line, the bar at the display's foot or its top.</summary>
    [UiTheory]
    [InlineData(Edge.Bottom)]
    [InlineData(Edge.Top)]
    public void AColoursPickerOpensInItsCard(Edge barEdge) => Drive(barEdge, null, probe =>
    {
        probe.Open();
        probe.Nav(PanelPage.Appearance);
        probe.Tab(LookPart.Widgets);
        probe.Check($"colour-{barEdge}", PanelHitKind.Head, Background);
    });

    /// <summary>§670: on the second display at 150 %, its own panel: a colour's picker in its card in that display's px.</summary>
    [UiFact]
    public void AColoursPickerOpensInItsCardOnASecondDisplayAtAnotherScale() =>
        Drive(Edge.Bottom, "-2560,0,2560,1440,144;0,0,1920,1080,96", probe =>
        {
            probe.Open();
            probe.Nav(PanelPage.Appearance);
            probe.Tab(LookPart.Widgets);
            probe.Check("colour-second", PanelHitKind.Head, Background);
            });

    /// <summary>
    /// §531 (the person, 2026-11-07: "the add widget button still opens the dropdown at the wrong place"), §575: the edit
    /// bar's "+ Add" opens its list, a flyout of the settings' look, §584 12 DIP off the edit bar (over it from an edit bar at
    /// the display's foot), §593 hung from the whole bar, §810 a gallery's width about its middle, no narrower than it, all on the work area — another flyout open or none (it takes
    /// that one's place), the bar along the display's foot or top.
    /// </summary>
    [UiTheory]
    [InlineData(Edge.Bottom, true)]
    [InlineData(Edge.Bottom, false)]
    [InlineData(Edge.Top, true)]
    [InlineData(Edge.Top, false)]
    public void TheAddListOpensUnderTheAddButton(Edge barEdge, bool open) => Drive(barEdge, null, probe =>
    {
        probe.Open();
        if (!open)
        {
            probe.Close();
        }
        probe.CheckAdd($"add-{barEdge}-{(open ? "open" : "closed")}", probe.Spot(PanelHitKind.Add), over: barEdge == Edge.Top);
    });

    /// <summary>§531: on a second display at 100 % the add list under its own edit bar, about its middle, in that display's px, another flyout open there or none.</summary>
    [UiFact]
    public void TheAddListOpensUnderTheAddButtonOnASecondDisplayAtAnotherScale() =>
        Drive(Edge.Bottom, "-2560,0,2560,1440,144;0,0,1920,1080,96", probe =>
        {
            probe.Open();
            probe.Close();
            probe.CheckAdd("second-add-closed", probe.Spot(PanelHitKind.Add, "", onRight: true), over: false);
            probe.Click(probe.Spot(PanelHitKind.Nav, nameof(PanelPage.Karpo), onRight: true).Center);
            probe.Pump(1200);
            probe.CheckAdd("second-add-open", probe.Spot(PanelHitKind.Add, "", onRight: true), over: false);
        });

    /// <summary>
    /// §682: a row that only acts at its line's end — the taskbar menu's Add an entry (Taskbar › Behavior's expander opened) —
    /// unfolds what it adds under its line, as a dropdown; §816 one of them clicked is added. (§628: Add a layout opens a page,
    /// no list: AddLayoutStageTests.)
    /// </summary>
    [UiFact]
    public void AFootButtonsListOpensUnderItsLineAndAdds() => Drive(Edge.Bottom, null, probe =>
    {
        probe.Open();
        probe.Nav(PanelPage.Taskbar);
        var menu = "Taskbar/" + S.DockTaskbarBehaviour + "/" + S.SettingsBarMenuHeader;
        probe.Click(probe.Seek(PanelHitKind.Head, menu).Center);
        var add = menu + "/" + S.SettingsBarMenuAdd;
        probe.Check("foot-entry", PanelHitKind.Pop, add);
        probe.Unfold(PanelHitKind.Pop, add);
        // The first it has to add: Show desktop.
        int Added() => System.Text.RegularExpressions.Regex.Count(probe.ConfigText(), $"\"{nameof(BarMenuAction.ShowDesktop)}\"", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        var before = Added();
        probe.Click(probe.Seek(PanelHitKind.Act, $"{add}/{PanelPickers.BodyKey}#0").Center);
        var until = Environment.TickCount64 + 5000;
        while (Added() == before && Environment.TickCount64 < until)
        {
            probe.Pump(100);
        }
        Assert.Equal(before + 1, Added());
    });

    /// <summary>
    /// The pictures (KARPO_PNG_DIR, 150 %, dark, the stage's windows laid one over the other on a backdrop of a colour nothing
    /// draws): a dropdown open in its card (picker-language), a search's finds under a line of another card (picker-country:
    /// Public holidays › Add a country, "sw" typed), one on a scrolled page (picker-font); and the panel opening up from an
    /// edit bar at the display's foot, a dropdown open (picker-up).
    /// </summary>
    [UiFact]
    public void PanelPickerPictures()
    {
        Drive(Edge.Bottom, null, probe =>
        {
            probe.Open();
            probe.Unfold(PanelHitKind.Head, Language);
            probe.PictureOfPage("picker-language");
            probe.Click(probe.Seek(PanelHitKind.Head, Language).Center);
            var holidays = General + S.SettingsSectionsServices + "/" + S.CoreHolidaysName;
            probe.Click(probe.Seek(PanelHitKind.Head, holidays).Center);
            probe.Unfold(PanelHitKind.Pop, holidays + "/" + S.CoreHolidaysAdd);
            probe.Find(holidays + "/" + S.CoreHolidaysAdd, "sw");
            probe.PictureOfPage("picker-country");
            probe.Nav(PanelPage.Appearance);
            probe.Tab(LookPart.Widgets);
            probe.Unfold(PanelHitKind.Head, Font);
            probe.PictureOfPage("picker-font");
            });
        Drive(Edge.Top, null, probe =>
        {
            probe.Open();
            probe.Unfold(PanelHitKind.Head, Language);
            probe.PictureOfPage("picker-up");
            });
    }

    /// <summary>§531's pictures, §575: the add list's flyout open under the edit bar's "+ Add" (add-open); over it from an edit bar at the display's foot (add-up).</summary>
    [UiFact]
    public void TheAddListPictures()
    {
        Drive(Edge.Bottom, null, probe =>
        {
            probe.Open();
            probe.Picture("add-open", probe.Spot(PanelHitKind.Add), flyout: true);
            probe.Close();
        });
        Drive(Edge.Top, null, probe =>
        {
            probe.Open();
            probe.Picture("add-up", probe.Spot(PanelHitKind.Add), flyout: true);
            probe.Close();
        });
    }

    private void Drive(Edge barEdge, string? displays, Action<Probe> run) => Drive(output, barEdge, displays, run);

    /// <summary>
    /// The stage dock on a desktop of its own, a bar at <paramref name="barEdge"/> on <paramref name="displays"/>, driven by
    /// <paramref name="run"/> on a thread there (PanelPopupToggleTests too); its config as <paramref name="dress"/> has it, where given.
    /// </summary>
    internal static void Drive(ITestOutputHelper output, Edge barEdge, string? displays, Action<Probe> run, Action<Config>? dress = null)
    {
        var folder = Path.Combine(Path.GetTempPath(), "karpo-tests", "popup-" + Guid.NewGuid().ToString("N")[..12]);
        Directory.CreateDirectory(folder);
        var config = new Config();
        foreach (var kind in new[] { BarKind.Start, BarKind.Tray, BarKind.Volume })
        {
            var made = kind.New();
            made.Section = kind == BarKind.Start ? BarSection.Start : BarSection.End;
            config.DefaultLayout.Islands.Add(made);
        }
        Sections.Order(config.DefaultLayout.Islands);
        config.Screens.Add(new Screen { Id = "stage", Name = "Stage", Edge = barEdge });
        dress?.Invoke(config);
        File.WriteAllText(Path.Combine(folder, "config.json"), config.ToJson());
        var name = "karpo-popup-" + Guid.NewGuid().ToString("N");
        HDESK desktop;
        fixed (char* chars = name)
        {
            desktop = CreateDesktopW(chars, null, null, 0, 0x10000000u /* GENERIC_ALL */, null);
        }
        Assert.True(desktop != HDESK.NULL, $"CreateDesktopW failed: {Marshal.GetLastSystemError()}");
        var dock = InputReachesTheBarsTests.StageDock.Start(name, folder, displays);
        var said = new StringBuilder();
        Exception? failed = null;
        try
        {
            var thread = new Thread(() =>
            {
                try
                {
                    Assert.True(SetThreadDesktop(desktop), $"SetThreadDesktop failed: {Marshal.GetLastSystemError()}");
                    _ = SetThreadDpiAwarenessContext(DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2);
                    var probe = new Probe(dock, said);
                    _ = probe.Read("stage-map.json", wait: true);
                    probe.Pump(1500);
                    run(probe);
                    probe.Finish();
                }
                catch (Exception error)
                {
                    failed = error;
                }
            });
            thread.Start();
            thread.Join();
        }
        finally
        {
            dock.Dispose();
            HiddenDesktop.Close(desktop);
            output.WriteLine(said.ToString());
            if (File.Exists(Path.Combine(folder, "local", "karpo.log")))
            {
                output.WriteLine(File.ReadAllText(Path.Combine(folder, "local", "karpo.log")));
            }
        }
        if (failed is not null)
        {
            throw new Xunit.Sdk.XunitException("On the dock's desktop: " + failed);
        }
        try
        {
            Directory.Delete(folder, recursive: true);
        }
        catch (IOException)
        {
        }
    }

    /// <summary>A thing to press on (stage-edit.json): what it is and where, in screen px.</summary>
    internal sealed record Spot(string Hit, int Index, string Key, RECT Rect)
    {
        public POINT Center => new() { x = (Rect.left + Rect.right) / 2, y = (Rect.top + Rect.bottom) / 2 };

        public override string ToString() => $"{Hit} {Key} {Rect.left},{Rect.top}..{Rect.right},{Rect.bottom}";
    }

    /// <summary>The drive and the checks, on a thread on the dock's desktop.</summary>
    internal sealed class Probe(InputReachesTheBarsTests.StageDock dock, StringBuilder said)
    {
        private readonly List<string> wrong = [];

        /// <summary>
        /// §699: the dock told a window was minimized or restored (FrontWatch.WM_KARPO_MINIMIZED, posted to its host): every
        /// bar's app buttons worked out again (Dock.WindowsChanged), as the person's windows coming and going do; a moment after.
        /// </summary>
        public void WindowsChanged()
        {
            var host = HWND.NULL;
            fixed (char* name = DockHost.ClassName)
            {
                while ((host = FindWindowExW(HWND.NULL, host, name, null)) != HWND.NULL)
                {
                    uint pid = 0;
                    _ = GetWindowThreadProcessId(host, &pid);
                    if (pid == dock.Pid)
                    {
                        break;
                    }
                }
            }
            Assert.True(host != HWND.NULL, "the dock's host window was not found");
            _ = PostMessageW(host, FrontWatch.WM_KARPO_MINIMIZED, 0, 0);
            Pump(1500);
        }

        /// <summary>A second start: edit mode, §575 the Karpo entry's flyout open.</summary>
        public void Open()
        {
            Assert.True(Host() is { } host && PostMessageW(host, SecondStart.Message, 0, 0), "no dock host");
            Pump(1500);
            _ = Spot(PanelHitKind.Nav);
        }

        /// <summary>§575: an entry: its flyout (nothing where it is open already).</summary>
        public void Nav(PanelPage page)
        {
            if (PageShown() != page.ToString())
            {
                Click(Spot(PanelHitKind.Nav, page.ToString()).Center);
            }
        }

        /// <summary>§575: the flyout open on the screen ("Page"), and whether it hangs up from its entry (the edit bar under it).</summary>
        public bool PanelOpensUp()
        {
            var page = Read("stage-edit.json").First(spot => spot.Hit == "Page");
            var entry = Spot(PanelHitKind.Nav, page.Key).Rect;
            return page.Rect.bottom <= entry.top;
        }

        /// <summary>
        /// The thing of <paramref name="part"/> of the row keyed <paramref name="key"/> itself on the open page, the page wheeled
        /// till it is in sight: down from where it stands, then from its top.
        /// </summary>
        public Spot Seek(PanelHitKind part, string key)
        {
            var named = $"{part}:{key}";
            for (var pass = 0; pass < 2; pass++)
            {
                RECT? last = null;
                for (var notch = 0; notch < 40; notch++)
                {
                    var spots = Read("stage-edit.json");
                    var page = spots.First(spot => spot.Hit == "Page").Rect;
                    var found = spots.FirstOrDefault(spot => spot.Hit == "Deck" && spot.Key == named && Inside(spot.Rect, page));
                    if (found is not null && found.Rect.top >= page.top + 80 && found.Rect.bottom <= page.bottom - 80)
                    {
                        return found;
                    }
                    // Wheeled to the page's end: it stands as near it as it can (a short page's last row in its last 80 px).
                    if (found is not null && last is { } was && was.top == found.Rect.top)
                    {
                        return found;
                    }
                    last = found?.Rect;
                    Wheel(-1);
                }
                Wheel(40);
            }
            Assert.Fail($"no {part} {key} came into sight");
            return null!;
        }

        /// <summary>§670, §682: the cells and the search of the picker of row <paramref name="key"/> where it stands open, top first; none shut.</summary>
        public List<Spot> Picker(string key) => [.. Read("stage-edit.json").Where(spot => spot.Hit == "Deck"
            && (spot.Key.StartsWith($"{PanelHitKind.Act}:{key}/{PanelPickers.BodyKey}", StringComparison.Ordinal) || spot.Key == $"{PanelHitKind.Text}:{key}/{PanelPickers.SearchKey}"))
            .OrderBy(spot => spot.Rect.top).ThenBy(spot => spot.Rect.left)];

        /// <summary>Until the picker of row <paramref name="key"/> stands open (<paramref name="open"/>) or shut, five seconds at most, and the page's glide to it (§671); whether it came to that.</summary>
        public bool WaitPicker(string key, bool open)
        {
            var until = Environment.TickCount64 + 5000;
            while (Picker(key).Count > 0 != open && Environment.TickCount64 < until)
            {
                Pump(50);
            }
            Pump(600);
            return Picker(key).Count > 0 == open;
        }

        /// <summary>The <paramref name="part"/> of row <paramref name="key"/> sought and pressed: its picker open.</summary>
        public void Unfold(PanelHitKind part, string key)
        {
            Press(Seek(part, key).Center);
            Assert.True(WaitPicker(key, open: true), $"{key} opened nothing");
        }

        /// <summary>§676: <paramref name="words"/> typed into the search of the open picker of row <paramref name="key"/>, and what it finds let come.</summary>
        public void Find(string key, string words)
        {
            var box = Seek(PanelHitKind.Text, key + "/" + PanelPickers.SearchKey);
            Click(box.Center);
            var flyout = Target(box.Center);
            foreach (var c in words)
            {
                _ = PostMessageW(flyout, WM.WM_CHAR, c, 0);
            }
            Pump(1500);
        }

        /// <summary>§592: the Appearance's tab of <paramref name="part"/> chosen, its rows under the tabs.</summary>
        public void Tab(LookPart part)
        {
            Click(Spot(PanelHitKind.Tab, "Appearance/" + PanelTabs.Mark + LookParts.Name(part)).Center);
            Pump(400);
        }

        /// <summary>§532: the page wheeled down, a notch at a time, till the <paramref name="hit"/> of row <paramref name="key"/> stands in its viewport.</summary>

        public void WheelTo(PanelHitKind hit, string key)
        {
            for (var notch = 0; notch < 20 && InSight(hit, key).Count == 0; notch++)
            {
                Wheel(-1);
            }
            Assert.NotEmpty(InSight(hit, key));
        }

        /// <summary>The wheel over §575 the flyout open: <paramref name="notches"/> (negative: down).</summary>
        public void Wheel(int notches)
        {
            var page = Read("stage-edit.json").First(spot => spot.Hit == "Page").Rect;
            var at = new POINT { x = (page.left + page.right) / 2, y = (page.top + page.bottom) / 2 };
            var flyout = GetAncestor(WindowFromPoint(at), GA.GA_ROOT);
            _ = PostMessageW(flyout, WM.WM_MOUSEWHEEL, (WPARAM)(nuint)(uint)((notches * 120) << 16), (LPARAM)(nint)((at.y << 16) | (at.x & 0xFFFF)));
            Pump(800);
        }

        /// <summary>
        /// The <paramref name="part"/> of row <paramref name="key"/> pressed: its picker opens in its card, no popup with it —
        /// directly under its line, inside the page's sides, the first of it in sight —; pressed again it is shut.
        /// </summary>
        public void Check(string name, PanelHitKind part, string key)
        {
            Press(Seek(part, key).Center);
            if (!WaitPicker(key, open: true))
            {
                wrong.Add($"{name}: {key} opened nothing");
                return;
            }
            if (Menus().Count > 0)
            {
                wrong.Add($"{name}: a popup opened too");
            }
            var spots = Read("stage-edit.json");
            var page = spots.First(spot => spot.Hit == "Page").Rect;
            var display = spots.First(spot => spot.Hit == "Work" && spots.Any(flyout => flyout.Hit == "Flyout" && flyout.Key.Equals(spot.Key, StringComparison.OrdinalIgnoreCase)));
            var line = spots.First(spot => spot.Hit == "Deck" && spot.Key == $"{part}:{key}").Rect;
            var cells = Picker(key);
            said.AppendLine($"{name}: line {Text(line)}; {cells.Count} cells from {Text(cells[0].Rect)} to {Text(cells[^1].Rect)}; page {Text(page)}; work {Text(display.Rect)} at {display.Index} dpi");
            // Under its line: the card's own air and a name over its choices between them at the most.
            var off = cells[0].Rect.top - line.bottom;
            if (off < 0 || off > 64 * display.Index / 96)
            {
                wrong.Add($"{name}: the picker begins {off} px under its line {Text(line)}");
            }
            if (cells.Any(cell => cell.Rect.left < page.left || cell.Rect.right > page.right))
            {
                wrong.Add($"{name}: the picker passes the page's sides {page.left}..{page.right}");
            }
            if (!Inside(cells[0].Rect, page))
            {
                wrong.Add($"{name}: the picker's first {Text(cells[0].Rect)} is not in sight on the page {Text(page)}");
            }
            if (!Inside(page, display.Rect))
            {
                wrong.Add($"{name}: the page {Text(page)} is not all on the work area {Text(display.Rect)}");
            }
            Press(Seek(part, key).Center);
            if (!WaitPicker(key, open: false))
            {
                wrong.Add($"{name}: pressed again, its picker stands open");
            }
        }

        /// <summary>
        /// §593: <paramref name="add"/> ("+ Add") pressed: the add page hangs from the whole edit bar, §810 about its middle and
        /// no narrower, 12 DIP off it — under it, over it from an edit bar at the display's foot (<paramref name="over"/>) —, all on the
        /// work area; Add again closes it.
        /// </summary>
        public void CheckAdd(string name, Spot add, bool over)
        {
            var before = Read("stage-edit.json").FirstOrDefault(spot => spot.Hit == "Page")?.Rect;
            Click(add.Center);
            var until = Environment.TickCount64 + 5000;
            Spot? shown;
            while (((shown = Read("stage-edit.json").FirstOrDefault(spot => spot.Hit == "Page")) is null || shown.Key != nameof(PanelPage.Add)
                || (before is { } was && shown.Rect.left == was.left && shown.Rect.top == was.top)) && Environment.TickCount64 < until)
            {
                Pump(100);
            }
            if (shown is null || shown.Key != nameof(PanelPage.Add))
            {
                wrong.Add($"{name}: Add opened {shown?.Key ?? "nothing"}");
                return;
            }
            Pump(300);
            var spots = Read("stage-edit.json");
            var page = spots.First(spot => spot.Hit == "Page").Rect;
            var deck = spots.First(spot => spot.Hit == "EditBar" && Inside(add.Rect, spot.Rect));
            var bar = deck.Rect;
            var display = spots.First(spot => spot.Hit == "Work" && spot.Key.Equals(deck.Key, StringComparison.OrdinalIgnoreCase));
            var (work, scale) = (display.Rect, display.Index / 96f);
            said.AppendLine($"{name}: Add {add}; page {Text(page)}; edit bar {Text(bar)}; work {Text(work)} at {display.Index} dpi");
            var air = (int)MathF.Round(Beak.GapDip * scale, MidpointRounding.AwayFromZero);
            if (Math.Abs((over ? bar.top - page.bottom : page.top - bar.bottom) - air) > 1)
            {
                wrong.Add($"{name}: the add page {Text(page)} is not {air} px {(over ? "over" : "under")} its edit bar {Text(bar)}");
            }
            if (page.left > bar.left + 1 || page.right < bar.right - 1 || Math.Abs(page.left + page.right - bar.left - bar.right) > 2)
            {
                wrong.Add($"{name}: the add page {Text(page)} is not about its edit bar {Text(bar)}, no narrower");
            }
            if (page.left < work.left || page.top < work.top || page.right > work.right || page.bottom > work.bottom)
            {
                wrong.Add($"{name}: the add page {Text(page)} is not all on the work area {Text(work)}");
            }
            Click(add.Center);
        }

        private static bool Inside(RECT inner, RECT outer) =>
            inner.left >= outer.left && inner.top >= outer.top && inner.right <= outer.right && inner.bottom <= outer.bottom;

        /// <summary>§575: the flyout open closed by its entry clicked again; nothing where none is open.</summary>
        public void Close()
        {
            if (PageShown() is not { } open)
            {
                return;
            }
            Click((open == nameof(PanelPage.Add) ? Spot(PanelHitKind.Add) : Spot(PanelHitKind.Nav, open)).Center);
            Pump(800);
            Assert.Null(PageShown());
        }

        /// <summary>
        /// <paramref name="control"/> pressed, its popup let land (§575 an entry's, <paramref name="flyout"/>: its flyout), and
        /// the display as the screen shows it saved as <paramref name="name"/>-dark.png.
        /// </summary>
        public void Picture(string name, Spot control, bool flyout = false)
        {
            Click(control.Center);
            var until = Environment.TickCount64 + 5000;
            while (!Read("stage-edit.json").Any(spot => spot.Hit == (flyout ? "Page" : "Menu")) && Environment.TickCount64 < until)
            {
                Pump(100);
            }
            Pump(600);
            // The open panel, or the folded edit bar the control is on.
            var spots = Read("stage-edit.json");
            var area = (spots.FirstOrDefault(spot => spot.Hit == "Page") ?? spots.First(spot => spot.Hit == "EditBar" && Inside(control.Rect, spot.Rect))).Rect;
            var menu = Read("stage-edit.json").FirstOrDefault(spot => spot.Hit == "Menu")?.Rect ?? area;
            // The panel and the popup, and some of the display round them.
            area = new RECT { left = Math.Min(area.left, menu.left) - 60, top = Math.Max(0, Math.Min(area.top, menu.top) - 60), right = Math.Max(area.right, menu.right) + 60, bottom = Math.Min(1440, Math.Max(area.bottom, menu.bottom) + 60) };
            Shot(name, area);
            said.AppendLine($"{name}: control {control}; popup {Text(menu)}");
        }

        /// <summary>The open page and some of the display round it, saved as <paramref name="name"/>-dark.png.</summary>
        public void PictureOfPage(string name)
        {
            var page = Read("stage-edit.json").First(spot => spot.Hit == "Page").Rect;
            Shot(name, new RECT { left = page.left - 60, top = Math.Max(0, page.top - 60), right = page.right + 60, bottom = Math.Min(1440, page.bottom + 60) });
        }

        /// <summary><paramref name="area"/> of the screen (px) as the dock's windows show it now, saved as <paramref name="name"/>-dark.png.</summary>
        public void Shot(string name, RECT area) =>
            WindowShots.WritePng(Pixels(area, name), area.right - area.left, area.bottom - area.top, Path.Combine(Offscreen.Pictures, $"{name}-dark.png"));

        /// <summary>The dock's windows in sight over <paramref name="area"/> (screen px), as the screen shows them: BGRA, row by row.</summary>
        public byte[] Pixels(RECT area, string name = "")
        {
            List<HWND> mine = [];
            for (var at = GetTopWindow(HWND.NULL); at != HWND.NULL; at = GetWindow(at, GW_HWNDNEXT))
            {
                uint pid = 0;
                _ = GetWindowThreadProcessId(at, &pid);
                if (pid == dock.Pid && IsWindowVisible(at))
                {
                    mine.Add(at);
                }
            }
            return FrameFilm.Snap(area, mine, 0, name).Pixels;
        }

        public void Finish()
        {
            said.AppendLine("wrong:");
            foreach (var line in wrong)
            {
                said.AppendLine("  " + line);
            }
            Assert.True(dock.Running, "the dock ended");
            Assert.True(wrong.Count == 0, string.Join(Environment.NewLine, wrong));
        }

        /// <summary>§525: the dock's menus in sight now (a popup of the panel, the add list, the errors' list).</summary>
        public List<HWND> Menus() => [.. Plan().Where(entry => entry.Stratum == Stratum.Menu && IsWindowVisible(entry.Window)).Select(entry => entry.Window)];

        /// <summary>The edit bar's window, the panel's.</summary>
        /// <summary>§606: the stratum of the window a press at <paramref name="at"/> goes to (screen px); null for one not Karpo's.</summary>
        public Stratum? StratumAt(POINT at) => Plan().Where(entry => entry.Window == Target(at)).Select(entry => (Stratum?)entry.Stratum).FirstOrDefault();

        public HWND Deck() => Plan().First(entry => entry.Stratum == Stratum.EditBar && IsWindowVisible(entry.Window)).Window;

        /// <summary>The menu the dock has open (stage-edit.json's "Menu"), where it stands; null for none.</summary>
        public Spot? Menu() => Read("stage-edit.json").FirstOrDefault(spot => spot.Hit == "Menu");

        /// <summary>The page the open panel shows (stage-edit.json's "Page"); null folded.</summary>
        public string? PageShown() => Read("stage-edit.json").FirstOrDefault(spot => spot.Hit == "Page")?.Key;

        /// <summary>The panel's things of <paramref name="part"/> on the open page in sight, whose key starts with <paramref name="key"/>, top first.</summary>
        public List<Spot> InSight(PanelHitKind part, string key = "")
        {
            var spots = Read("stage-edit.json");
            var page = spots.First(spot => spot.Hit == "Page").Rect;
            var (top, bottom) = (page.top + 80, page.bottom - 80);
            return [.. spots.Where(spot => spot.Hit == "Deck" && spot.Index == (int)part && spot.Key.StartsWith(part + ":" + key, StringComparison.Ordinal) && spot.Rect.top >= top && spot.Rect.bottom <= bottom).OrderBy(spot => spot.Rect.top)];
        }

        /// <summary>Until a menu is in sight (<paramref name="open"/>) or none is, five seconds at most, and a moment to land; whether it came to that.</summary>
        public bool WaitMenu(bool open)
        {
            var until = Environment.TickCount64 + 5000;
            while (Menus().Count > 0 != open && Environment.TickCount64 < until)
            {
                Pump(50);
            }
            Pump(300);
            return Menus().Count > 0 == open;
        }

        /// <summary>
        /// <paramref name="act"/> done and watched for <paramref name="ms"/>: whether <paramref name="open"/> at each moment, as fast
        /// as it can be asked (o open, c closed).
        /// </summary>
        public string Watch(Action act, Func<bool> open, int ms = 1500)
        {
            var states = new StringBuilder();
            var clock = System.Diagnostics.Stopwatch.StartNew();
            act();
            while (clock.ElapsedMilliseconds < ms)
            {
                Pump(5);
                states.Append(open() ? 'o' : 'c');
            }
            return states.ToString();
        }

        /// <summary>A key going down on <paramref name="window"/>, with Alt held where asked (a system key, its context code set).</summary>
        public void Key(HWND window, int key, bool alt = false)
        {
            said.AppendLine($"  key {key:X}{(alt ? " with Alt" : "")} on {(nint)window:X}");
            _ = PostMessageW(window, (uint)(alt ? WM.WM_SYSKEYDOWN : WM.WM_KEYDOWN), (WPARAM)(nuint)key, alt ? (LPARAM)(nint)(1 << 29) : 0);
        }

        /// <summary>Something wrong, said at the end.</summary>
        public void Wrong(string what) => wrong.Add(what);

        /// <summary>The dock's config file as it stands.</summary>
        public string ConfigText()
        {
            for (var tries = 0; ; tries++)
            {
                try
                {
                    return File.ReadAllText(Path.Combine(dock.Folder, "config.json"));
                }
                catch (IOException) when (tries < 100)
                {
                    Pump(50);
                }
            }
        }

        /// <summary>Escape on the open menu: it closes, the panel stays.</summary>
        public void Escape()
        {
            foreach (var (menu, _) in Plan().Where(entry => entry.Stratum == Stratum.Menu && IsWindowVisible(entry.Window)))
            {
                _ = PostMessageW(menu, WM.WM_KEYDOWN, VK.VK_ESCAPE, 0);
            }
            Pump(700);
        }

        /// <summary>The edit bar's or the panel's thing of <paramref name="part"/>, whose key starts with <paramref name="key"/>, on the display on the right where asked.</summary>
        public Spot Spot(PanelHitKind part, string key = "", bool onRight = false)
        {
            var until = Environment.TickCount64 + 10_000;
            while (true)
            {
                var found = Read("stage-edit.json").Where(spot => spot.Hit == "Deck" && spot.Index == (int)part && spot.Key.StartsWith(part + ":" + key, StringComparison.Ordinal)).ToList();
                if ((onRight ? found.Where(spot => spot.Rect.left >= 0) : found.Where(spot => spot.Rect.left < 0 || !found.Any(other => other.Rect.left < 0))).FirstOrDefault() is { } spot)
                {
                    return spot;
                }
                Assert.True(Environment.TickCount64 < until, $"the edit bar shows no {part} {key}");
                Pump(250);
            }
        }

        /// <summary>§593: the pointer moved to <paramref name="at"/> (screen px), no button held, and a moment after it.</summary>
        public void Move(POINT at)
        {
            said.AppendLine($"  move to {at.x},{at.y}");
            Post(Target(at), WM.WM_MOUSEMOVE, at, 0);
            Pump(900);
        }

        /// <summary>§593: the pointer gone off the window at <paramref name="at"/> (screen px), as Windows says it, and a moment after it.</summary>
        public void Leave(POINT at)
        {
            _ = PostMessageW(Target(at), WM.WM_MOUSELEAVE, 0, 0);
            Pump(900);
        }

        /// <summary>A click and a moment after it.</summary>
        public void Click(POINT at)
        {
            Press(at);
            Pump(900);
        }

        /// <summary>
        /// A press and its release at <paramref name="at"/> (screen px), as MenuToggleTests.Press hands them out. §525: and as
        /// Windows hands a click to a window that answers it with its activation — the open panel does (Dock.DeckMessage's
        /// WM_MOUSEACTIVATE, by the real pointer, which a stage desktop never has) —: the menu that had the activation loses
        /// it (WM_ACTIVATE) after the hook heard the press and before the press itself comes.
        /// </summary>
        public void Press(POINT at)
        {
            var target = Target(at);
            said.AppendLine($"  press at {at.x},{at.y}");
            if (Sink() is { } sink)
            {
                nuint result;
                _ = SendMessageTimeoutW(sink, PressHook.WM_KARPO_PRESS, (WPARAM)(nuint)(WM.WM_LBUTTONDOWN | PressHook.StagedBit), EditFollowHook.Pack(at), 0, 10_000, &result);
            }
            if (Plan().Any(entry => entry.Window == target && entry.Stratum == Stratum.EditBar) && Read("stage-edit.json").Any(spot => spot.Hit == "Page"))
            {
                foreach (var menu in Menus().Where(menu => menu != target))
                {
                    nuint result;
                    _ = SendMessageTimeoutW(menu, WM.WM_ACTIVATE, 0 /* WA_INACTIVE */, (LPARAM)(nint)target, 0, 10_000, &result);
                }
            }
            Post(target, WM.WM_MOUSEMOVE, at, 0);
            Post(target, WM.WM_LBUTTONDOWN, at, 1);
            Post(target, WM.WM_MOUSEMOVE, at, 1);
            Post(target, WM.WM_LBUTTONUP, at, 0);
        }

        /// <summary>
        /// §551: a press at <paramref name="from"/>, the pointer moved to <paramref name="to"/> in steps with the button held,
        /// let go there (screen px): a drag, as Windows hands one to the window under the press, which captures it.
        /// </summary>
        public void Drag(POINT from, POINT to, int steps = 12)
        {
            var target = Target(from);
            said.AppendLine($"  drag {from.x},{from.y} to {to.x},{to.y}");
            if (Sink() is { } sink)
            {
                nuint result;
                _ = SendMessageTimeoutW(sink, PressHook.WM_KARPO_PRESS, (WPARAM)(nuint)(WM.WM_LBUTTONDOWN | PressHook.StagedBit), EditFollowHook.Pack(from), 0, 10_000, &result);
            }
            Post(target, WM.WM_MOUSEMOVE, from, 0);
            Post(target, WM.WM_LBUTTONDOWN, from, 1);
            Pump(100);
            for (var step = 1; step <= steps; step++)
            {
                Post(target, WM.WM_MOUSEMOVE, new POINT { x = from.x + ((to.x - from.x) * step / steps), y = from.y + ((to.y - from.y) * step / steps) }, 1);
                Pump(30);
            }
            Post(target, WM.WM_LBUTTONUP, to, 0);
            Pump(900);
        }

        /// <summary>§551: Ctrl+Z, as edit mode's keyboard hook hands it to the dock (EditFollowHook: WM_KARPO_FOLLOW, Undo).</summary>
        public void Undo()
        {
            Assert.True(Host() is { } host && PostMessageW(host, EditFollowHook.WM_KARPO_FOLLOW, (WPARAM)(nuint)(uint)FollowInput.Undo, 0), "no dock host");
            Pump(900);
        }

        private HWND Target(POINT at)
        {
            var info = new GUITHREADINFO { cbSize = (uint)sizeof(GUITHREADINFO) };
            var bar = Plan().FirstOrDefault(entry => entry.Stratum == Stratum.Bar).Window;
            return bar != HWND.NULL && GetGUIThreadInfo(GetWindowThreadProcessId(bar, null), &info) && info.hwndCapture != HWND.NULL
                ? info.hwndCapture
                : GetAncestor(WindowFromPoint(at), GA.GA_ROOT);
        }

        private HWND? Sink()
        {
            var at = HWND.NULL;
            fixed (char* name = "karpo.presses")
            {
                while ((at = FindWindowExW(HWND.HWND_MESSAGE, at, name, null)) != HWND.NULL)
                {
                    uint pid = 0;
                    _ = GetWindowThreadProcessId(at, &pid);
                    if (pid == dock.Pid)
                    {
                        return at;
                    }
                }
            }
            return null;
        }

        private static void Post(HWND window, uint message, POINT screen, uint keys)
        {
            RECT rect;
            _ = GetWindowRect(window, &rect);
            var (x, y) = (screen.x - rect.left, screen.y - rect.top);
            _ = PostMessageW(window, message, keys, (LPARAM)(nint)((y << 16) | (x & 0xFFFF)));
        }

        private HWND? Host()
        {
            var at = HWND.NULL;
            fixed (char* name = DockHost.ClassName)
            {
                while ((at = FindWindowExW(HWND.NULL, at, name, null)) != HWND.NULL)
                {
                    uint pid = 0;
                    _ = GetWindowThreadProcessId(at, &pid);
                    if (pid == dock.Pid)
                    {
                        return at;
                    }
                }
            }
            return null;
        }

        /// <summary>The plan the dock last applied, top first, each window with its stratum.</summary>
        private List<(HWND Window, Stratum Stratum)> Plan()
        {
            for (var tries = 0; ; tries++)
            {
                try
                {
                    using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(dock.Folder, "stage-z.json")));
                    return [.. json.RootElement.EnumerateArray().Select(entry => ((HWND)(nint)entry.GetProperty("hwnd").GetInt64(), Enum.Parse<Stratum>(entry.GetProperty("stratum").GetString()!)))];
                }
                catch (Exception error) when (error is IOException or JsonException && tries < 200)
                {
                    Pump(50);
                }
            }
        }

        public List<Spot> Read(string name, bool wait = false)
        {
            var until = Environment.TickCount64 + 60_000;
            while (true)
            {
                Assert.True(dock.Running, "the dock ended");
                try
                {
                    var path = Path.Combine(dock.Folder, name);
                    if (File.Exists(path))
                    {
                        using var json = JsonDocument.Parse(File.ReadAllText(path));
                        var spots = json.RootElement.EnumerateArray().Select(entry => new Spot(
                            entry.GetProperty("hit").GetString()!,
                            entry.GetProperty("index").GetInt32(),
                            entry.GetProperty("key").GetString()!,
                            new RECT
                            {
                                left = entry.GetProperty("x").GetInt32(),
                                top = entry.GetProperty("y").GetInt32(),
                                right = entry.GetProperty("x").GetInt32() + entry.GetProperty("w").GetInt32(),
                                bottom = entry.GetProperty("y").GetInt32() + entry.GetProperty("h").GetInt32(),
                            })).ToList();
                        if (spots.Count > 0 || !wait)
                        {
                            return spots;
                        }
                    }
                    else if (!wait)
                    {
                        return [];
                    }
                }
                catch (Exception error) when (error is IOException or JsonException)
                {
                    // Being written.
                }
                Assert.True(Environment.TickCount64 < until, $"the dock never wrote {name}");
                Pump(100);
            }
        }

        private static string Text(RECT r) => $"{r.left},{r.top}..{r.right},{r.bottom}";

        public void Pump(int ms)
        {
            var until = Environment.TickCount64 + ms;
            while (Environment.TickCount64 < until)
            {
                _ = MsgWaitForMultipleObjects(0, null, BOOL.FALSE, (uint)Math.Max(1, until - Environment.TickCount64), QS.QS_ALLINPUT);
                MSG msg;
                while (PeekMessageW(&msg, HWND.NULL, 0, 0, PM.PM_REMOVE))
                {
                    TranslateMessage(&msg);
                    DispatchMessageW(&msg);
                }
            }
        }
    }
}
