// The settings flyout's keys where they used to end nowhere (docs\pending\keyboard-settings.md, §NEW-K20 on):
//
//  - §NEW-K20: a picker's body that scrolls (§682) is walked whole by the keys — every choice a stop, each brought into the
//    body's band as the keys come to it —, and opens on the choice in force.
//  - §NEW-K21: a colour's spectrum and tracks take the keys' steps as the popup picker's do (§523): worn as they go, kept
//    as the keys leave the mixer or by Enter, put back by Escape.
//  - §NEW-K22: the flyout closed while its window has the keys hands them to its entry on the bar.
//  - §NEW-K23: a row removed by the keys hands them to the same button of the row now in its place.
//  - §NEW-K28: the arrows inside the flyout go to the nearest thing that way; Up from the top, back to the bar's entry.
//
// The layout's part without windows; the deck's as Windows hands its windows the keys, on a desktop of its own
// (KARPO_UI_TESTS=1). No key is pressed: each is the message Windows would send.

using System.Numerics;
using Karpo.Dock;
using Karpo.Tests.Islands;
using Karpo.Tests.Menus;
using TerraFX.Interop.Windows;
using TheDock = Karpo.Dock.Dock;

namespace Karpo.Tests.Edit;

public sealed unsafe class PanelKeysTests
{
    private const float Scale = 1.5f;

    private static readonly RectI Display = new(0, 0, 2880, 1620);

    private static EditDeckRoom Room() => new(Display, 0, 72, Work: new RectI(0, 0, 2880, 1548));

    private static Look Still => AddListPictures.LookFor(dark: true) with { Animations = false };

    private static EditDeckEvent Key(EditDeck deck, int key) => deck.Message(deck.Hwnd, WM.WM_KEYDOWN, (WPARAM)(nuint)key, 0).Happened;

    /// <summary>A page of one choice of <paramref name="count"/> (the <paramref name="chosen"/>th in force), a switch under it: a picker whose body scrolls where they are many.</summary>
    private static (SettingsContent Content, PanelRow Picker, string Body) Choices(int count, int chosen)
    {
        var kids = Enumerable.Range(0, count).Select(at => new FlyoutItem(100 + (uint)at, "Choice " + at, Checked: at == chosen)).ToList();
        var item = new FlyoutItem(6, "Font", Children: kids, PickOne: true, Value: new FlyoutValue("Choice " + chosen));
        var page = PanelRows.Page(PanelPage.Widget, "", "", [item, new FlyoutItem(8, "Below", Control: new FlyoutControl.Toggle(true))]);
        var picker = page.Rows[0];
        Assert.Equal(PanelRowKind.Picker, picker.Kind);
        return (new SettingsContent([page]), picker, picker.Key + "/" + PanelPickers.BodyKey);
    }

    private static PanelLayout Laid(SettingsContent content, PanelRow picker, string body, float by) =>
        new(new SettingsPanelTests.Words(), Scale, new PanelInput(0, content, PanelPage.Widget, new HashSet<string> { picker.Key }, Scrolls: new Dictionary<string, float> { [body] = by }), new Vector2(580 * Scale, 4000));

    /// <summary>
    /// §NEW-K20: a body past its most (§682) draws and takes presses in its band alone, and the keys stop on every choice of
    /// it: each one, come to from wherever the body was scrolled, stands whole in the band — down the list and back up it, the
    /// first with the body's top —; one in sight already moves nothing. A body that shows all of itself scrolls for nothing.
    /// </summary>
    [Fact]
    public void TheKeysStopOnEveryChoiceOfABodyThatScrolls()
    {
        var (content, picker, body) = Choices(60, chosen: 45);
        var layout = Laid(content, picker, body, 0);
        var line = layout.LineOf(body)!;
        var over = layout.PickerOverflow(line);
        Assert.True(over > 0, "sixty choices scroll");
        var band = layout.PickerBand(line);
        var shown = layout.PickerCells(line).Select(cell => cell.Hit).ToList();
        var stops = layout.Stops().Where(stop => stop.Key == body).ToList();
        Assert.True(shown.Count < 60, "some are out of its band");
        Assert.Equal(Enumerable.Range(0, 60).Select(at => 100 + (uint)at), stops.Select(stop => stop.Id));
        Assert.All(shown, hit => Assert.Contains(hit, stops));
        // One out of the band: nowhere to draw or press (RectOf), a stop all the same.
        var hidden = stops.First(stop => !shown.Contains(stop));
        Assert.True(layout.RectOf(hidden).IsEmpty);

        void Walk(IEnumerable<PanelHit> order, ref float by)
        {
            foreach (var stop in order)
            {
                var to = Laid(content, picker, body, by).PickerScrollTo(stop);
                Assert.NotNull(to);
                by = to.Value.Scroll;
                var then = Laid(content, picker, body, by);
                var cell = then.PickerCells(then.LineOf(body)!).Single(each => each.Hit == stop);
                Assert.Equal(to.Value.Rect, cell.Rect);
                Assert.True(cell.Rect.Y >= band.Y - 0.5f && cell.Rect.Bottom <= band.Bottom + 0.5f, $"{stop.Id} at {cell.Rect} out of {band}");
                Assert.False(then.RectOf(stop).IsEmpty);
            }
        }
        var scrolled = 0f;
        Walk(stops, ref scrolled);
        Walk(Enumerable.Reverse(stops), ref scrolled);
        // Back at the first: the body's top with it.
        Assert.Equal(0, scrolled);
        // The last, at its column's foot: as far as it scrolls.
        Assert.Equal(over, layout.PickerScrollTo(stops[^1])!.Value.Scroll);
        // In sight: nothing moves.
        var half = MathF.Round(over / 2);
        var mid = Laid(content, picker, body, half);
        var seen = mid.PickerCells(mid.LineOf(body)!).First(cell => cell.Rect.Y >= band.Y && cell.Rect.Bottom <= band.Bottom).Hit;
        Assert.Equal(half, mid.PickerScrollTo(seen)!.Value.Scroll);
        // No cell of it, and a body that does not scroll: nothing.
        Assert.Null(layout.PickerScrollTo(new PanelHit(PanelHitKind.Head, picker.Item.Id, Key: picker.Key)));
        Assert.Null(layout.PickerScrollTo(new PanelHit(PanelHitKind.Act, 999, 999, Key: body)));
        var (few, fewPicker, fewBody) = Choices(4, chosen: 1);
        var small = Laid(few, fewPicker, fewBody, 0);
        Assert.Equal(0, small.PickerOverflow(small.LineOf(fewBody)!));
        Assert.Null(small.PickerScrollTo(small.Stops().First(stop => stop.Key == fewBody)));
        Assert.Equal(4, small.Stops().Count(stop => stop.Key == fewBody));
    }

    /// <summary>§NEW-K20: the choice in force of a body is its ticked cell, in its band or not; none for a body with none, or one not shown.</summary>
    [Fact]
    public void TheChoiceInForceIsFoundOutOfTheBandToo()
    {
        var (content, picker, body) = Choices(60, chosen: 45);
        var layout = Laid(content, picker, body, 0);
        var chosen = layout.PickerChosen(body);
        Assert.Equal((PanelHitKind.Act, 145u, body), (chosen.Kind, chosen.Id, chosen.Key));
        Assert.DoesNotContain(layout.PickerCells(layout.LineOf(body)!), cell => cell.Hit == chosen);
        Assert.True(layout.PickerScrollTo(chosen)!.Value.Scroll > 0);
        Assert.True(layout.PickerChosen(picker.Key).IsNone);
        var (none, nonePicker, noneBody) = Choices(60, chosen: -1);
        Assert.True(Laid(none, nonePicker, noneBody, 0).PickerChosen(noneBody).IsNone);
    }

    /// <summary>
    /// §NEW-K20: Tab from the last choice in sight of a body that scrolls goes on to the next one, which the body scrolls into
    /// its band — till then Tab left the picker for the row under it, and the choices past the band could not be reached by the
    /// keys —; and a picker opened shows the choice in force.
    /// </summary>
    [UiFact]
    public void TabWalksPastTheBandAndAPickerOpensOnItsChoice()
    {
        WindowShots.OnHiddenDesktop("panel-keys-picker", (gfx, instance) =>
        {
            using var deck = new EditDeck(gfx, instance, 0);
            var (content, picker, body) = Choices(60, chosen: 45);
            deck.Memory = new PanelMemory();
            deck.Memory.Show(PanelPage.Widget);
            deck.Show(gfx, Still, Scale, Room(), EditDeckState.Plain, content, PanelPage.Widget);
            // Opened by its head: the choice in force in its band, though it stands past it unscrolled.
            var head = deck.Layout!.Controls(deck.Layout.LineOf(picker.Key)!).Single(each => each.Hit.Kind == PanelHitKind.Head).Hit;
            Assert.Equal(EditDeckAction.None, EditDeckClickTests.Click(deck, head).Action);
            var line = deck.Layout!.LineOf(body)!;
            Assert.True(deck.Layout.PickerOverflow(line) > 0);
            Assert.True(deck.Layout.PickerScroll(line) > 0);
            Assert.Contains(deck.Layout.PickerCells(line), cell => cell.Item.Checked == true && cell.Rect.Y >= deck.Layout.PickerBand(line).Y && cell.Rect.Bottom <= deck.Layout.PickerBand(line).Bottom + 0.5f);
            // Tab from its head through every choice: each has the keys in turn, in its band and in the flyout's sight.
            _ = Key(deck, VK.VK_TAB);
            for (var guard = 0; guard < 200 && deck.Focused != head; guard++)
            {
                _ = Key(deck, VK.VK_TAB);
            }
            Assert.Equal(head, deck.Focused);
            var seen = new List<uint>();
            for (var at = 0; at < 60; at++)
            {
                _ = Key(deck, VK.VK_TAB);
                var on = deck.Focused;
                Assert.Equal((PanelHitKind.Act, body), (on.Kind, on.Key));
                seen.Add(on.Id);
                var now = deck.Layout!;
                var rect = now.RectOf(on);
                Assert.False(rect.IsEmpty, $"{on.Id} has the keys out of its band");
                Assert.True(rect.Y >= now.Viewport.Y - 0.5f && rect.Bottom <= now.Viewport.Bottom + 0.5f, $"{on.Id} at {rect} out of sight of {now.Viewport}");
            }
            Assert.Equal(Enumerable.Range(0, 60).Select(at => 100 + (uint)at), seen);
            // And on, out of the picker, to the row under it.
            _ = Key(deck, VK.VK_TAB);
            Assert.Equal(PanelHitKind.Toggle, deck.Focused.Kind);
        });
    }

    // --- §NEW-K21: a colour by the keys ------------------------------------------------------------------------------

    private static readonly Argb Teal = new(255, 0, 128, 128);

    /// <summary>
    /// §NEW-K21: the popup picker's steps (§523, Flyout.MixKey): the spectrum's arrows a hundredth of its saturation (Left,
    /// Right) and of its brightness (Up, Down), Page Up and Page Down a tenth of its brightness; the hue's a degree and ten,
    /// the opacity's a percent and ten, Home and End a track's ends — all held at their ends, the alpha untouched by the hue
    /// and the spectrum, the colour by the opacity.
    /// </summary>
    [Theory]
    [InlineData(MixPart.Spectrum, VK.VK_LEFT, 180, 0.99, 0.50)]
    [InlineData(MixPart.Spectrum, VK.VK_RIGHT, 180, 1.00, 0.50)]
    [InlineData(MixPart.Spectrum, VK.VK_UP, 180, 1.00, 0.51)]
    [InlineData(MixPart.Spectrum, VK.VK_DOWN, 180, 1.00, 0.49)]
    [InlineData(MixPart.Spectrum, VK.VK_PRIOR, 180, 1.00, 0.60)]
    [InlineData(MixPart.Spectrum, VK.VK_NEXT, 180, 1.00, 0.40)]
    [InlineData(MixPart.Hue, VK.VK_LEFT, 179, 1.00, 0.50)]
    [InlineData(MixPart.Hue, VK.VK_RIGHT, 181, 1.00, 0.50)]
    [InlineData(MixPart.Hue, VK.VK_PRIOR, 190, 1.00, 0.50)]
    [InlineData(MixPart.Hue, VK.VK_NEXT, 170, 1.00, 0.50)]
    [InlineData(MixPart.Hue, VK.VK_HOME, 0, 1.00, 0.50)]
    [InlineData(MixPart.Hue, VK.VK_END, 360, 1.00, 0.50)]
    public void AKeyStepsTheColourAsThePopupPickersDoes(MixPart part, int key, double h, double s, double v)
    {
        var held = new Hsv(180, 1, 0.5);
        var from = ColorMix.ToArgb(held, 128);
        var stepped = PanelMix.Stepped(part, key, from, held);
        Assert.NotNull(stepped);
        var hsv = stepped.Value.Hsv;
        Assert.Equal((h, s, v), (Math.Round(hsv.H, 6), Math.Round(hsv.S, 6), Math.Round(hsv.V, 6)));
        Assert.Equal(ColorMix.ToArgb(hsv, 128), stepped.Value.Color);
    }

    /// <summary>§NEW-K21: the opacity's track steps the alpha alone, the hue held as it was; and the keys that are not a mixer's are left to the page.</summary>
    [Fact]
    public void TheOpacityStepsTheAlphaAndOtherKeysAreNotTheMixers()
    {
        var held = ColorMix.ToHsv(Teal);
        Argb Opacity(int key, Argb from) => PanelMix.Stepped(MixPart.Opacity, key, from, held)!.Value.Color;
        Assert.Equal(Teal with { A = ColorMix.Alpha(99) }, Opacity(VK.VK_LEFT, Teal));
        Assert.Equal(Teal with { A = ColorMix.Alpha(90) }, Opacity(VK.VK_NEXT, Teal));
        Assert.Equal(Teal with { A = 0 }, Opacity(VK.VK_HOME, Teal));
        Assert.Equal(Teal, Opacity(VK.VK_END, Teal with { A = 3 }));
        Assert.Equal(Teal with { A = ColorMix.Alpha(51) }, Opacity(VK.VK_RIGHT, Teal with { A = ColorMix.Alpha(50) }));
        Assert.Equal(held, PanelMix.Stepped(MixPart.Opacity, VK.VK_LEFT, Teal, held)!.Value.Hsv);
        // At an end: the same colour, nothing to wear.
        Assert.Equal(Teal, Opacity(VK.VK_RIGHT, Teal));
        var bright = new Hsv(180, 1, 1);
        Assert.Equal((ColorMix.ToArgb(bright), bright), PanelMix.Stepped(MixPart.Spectrum, VK.VK_UP, ColorMix.ToArgb(bright), bright)!.Value);
        // A track's Up and Down, the spectrum's Home and End, Tab, a letter: not the mixer's.
        foreach (var (part, key) in new[] { (MixPart.Hue, VK.VK_UP), (MixPart.Hue, VK.VK_DOWN), (MixPart.Opacity, VK.VK_UP), (MixPart.Opacity, VK.VK_DOWN),
            (MixPart.Spectrum, VK.VK_HOME), (MixPart.Spectrum, VK.VK_END), (MixPart.Spectrum, VK.VK_TAB), (MixPart.Hue, VK.VK_TAB), (MixPart.Opacity, (int)'A') })
        {
            Assert.Null(PanelMix.Stepped(part, key, Teal, held));
        }
    }

    private static (SettingsContent Content, PanelRow Accent, PanelRow Strip) Accent()
    {
        var config = MenuCorpus.Fresh();
        var bar = new BarSpot(MenuCorpus.Display, "One") { Attached = [MenuCorpus.Display] };
        var page = PanelRows.Page(PanelPage.Appearance, S.SettingsAppearanceHeader, PanelRows.GlyphOf(PanelPage.Appearance), TheDock.LooksItems(config, bar, true, [], LooksScope.Appearance));
        var strip = page.Rows.Single(row => row.Kind == PanelRowKind.Tabs);
        // The taskbar widgets' accent: a colour of its own hue.
        return (new SettingsContent([page]), strip.Rows[1].Rows.Single(row => row.Text == S.SettingsAppearanceCustomAccentHeader && row.Kind == PanelRowKind.Picker), strip);
    }

    /// <summary>
    /// §NEW-K21: with the keys on a colour's spectrum or a track, the arrows mix (till then the mixer took the keys and no key
    /// did anything): each step worn (Mix) from the one before, the pointer moving meanwhile mixing nothing; the spectrum and
    /// the tracks one mixer, the keys going between them keeping nothing; Tab out of the mixer keeps the colour once (MixKept),
    /// Enter keeps it too; Escape puts back the colour it started from (MixUndone) — and with nothing mixed is not the mixer's.
    /// </summary>
    [UiFact]
    public void TheKeysMixAColourOnItsSpectrumAndTracks()
    {
        WindowShots.OnHiddenDesktop("panel-keys-mix", (gfx, instance) =>
        {
            using var deck = new EditDeck(gfx, instance, 0);
            var (content, accent, strip) = Accent();
            var body = accent.Key + "/" + PanelPickers.BodyKey;
            deck.Memory = new PanelMemory();
            deck.Memory.Show(PanelPage.Appearance);
            deck.Memory.Open([strip.Rows[1].Key, accent.Key]);
            deck.Show(gfx, Still, Scale, Room(), EditDeckState.Plain, content, PanelPage.Appearance);
            deck.Land(PanelPage.Appearance, body, light: false);
            List<EditDeckEvent> told = [];
            deck.Invoked = told.Add;
            var cells = deck.Layout!.PickerCells(deck.Layout.LineOf(body)!);
            var spectrum = cells.Single(cell => cell is { Kind: PickerCellKind.Mix, Part: MixPart.Spectrum });
            var hue = cells.Single(cell => cell is { Kind: PickerCellKind.Mix, Part: MixPart.Hue });
            var start = ((FlyoutMix)hue.Item.Control!).Color;
            var held = ColorMix.ToHsv(start);
            void TabTo(PanelHit hit)
            {
                for (var guard = 0; guard < 400 && deck.Focused != hit; guard++)
                {
                    _ = Key(deck, VK.VK_TAB);
                }
                Assert.Equal(hit, deck.Focused);
            }
            TabTo(spectrum.Hit);
            Assert.Empty(told);
            // Nothing mixed yet: Escape is not the mixer's.
            Assert.False(deck.CancelMix());
            // Down on the spectrum: a hundredth darker, worn; again: from there.
            var first = Key(deck, VK.VK_DOWN);
            Assert.Equal((EditDeckAction.Mix, FlyoutEventKind.Mix, spectrum.Item.Id, PanelPage.Appearance, body), (first.Action, first.Mixed, first.Id, first.Page, first.Key));
            var darker = held with { V = Math.Clamp(held.V - 0.01, 0, 1) };
            Assert.Equal(ColorMix.ToArgb(darker, start.A), first.Color);
            var second = Key(deck, VK.VK_DOWN);
            darker = darker with { V = Math.Clamp(darker.V - 0.01, 0, 1) };
            Assert.Equal(ColorMix.ToArgb(darker, start.A), second.Color);
            // The pointer moving over the hue's track meanwhile mixes nothing: no button is held.
            var track = deck.Layout!.OnPanel(hue.Rect);
            Assert.NotEqual(EditDeckAction.Mix, deck.Message(deck.FlyoutHwnd, WM.WM_MOUSEMOVE, 0u, EditDeckClickTests.At(deck, track.Center, flyout: true)).Happened.Action);
            // On to the hue: the same mixer, nothing kept; a degree on, from the colour the spectrum left.
            _ = Key(deck, VK.VK_TAB);
            Assert.Equal(hue.Hit, deck.Focused);
            Assert.Empty(told);
            var turned = Key(deck, VK.VK_RIGHT);
            Assert.Equal((EditDeckAction.Mix, FlyoutEventKind.Mix, hue.Item.Id), (turned.Action, turned.Mixed, turned.Id));
            Assert.Equal(ColorMix.ToArgb(darker with { H = Math.Clamp(Math.Round(held.H) + 1, 0, ColorMix.MostHue) }, start.A), turned.Color);
            // Up on a track is not its own: nothing mixed by it.
            Assert.NotEqual(EditDeckAction.Mix, Key(deck, VK.VK_UP).Action);
            // Out of the mixer: kept, once, the colour it came to.
            for (var guard = 0; guard < 8 && deck.Focused.Kind == PanelHitKind.Mix; guard++)
            {
                _ = Key(deck, VK.VK_TAB);
            }
            Assert.NotEqual(PanelHitKind.Mix, deck.Focused.Kind);
            var kept = Assert.Single(told);
            Assert.Equal((EditDeckAction.Mix, FlyoutEventKind.MixKept, turned.Color, body), (kept.Action, kept.Mixed, kept.Color, kept.Key));
            told.Clear();
            // Again, and Enter: kept, said by the key itself; again, and Escape: the colour it started from.
            TabTo(hue.Hit);
            var again = Key(deck, VK.VK_NEXT);
            Assert.Equal(ColorMix.ToArgb(held with { H = Math.Clamp(Math.Round(held.H) - 10, 0, ColorMix.MostHue) }, start.A), again.Color);
            var entered = Key(deck, VK.VK_RETURN);
            Assert.Equal((EditDeckAction.Mix, FlyoutEventKind.MixKept, again.Color), (entered.Action, entered.Mixed, entered.Color));
            Assert.Equal(EditDeckAction.None, Key(deck, VK.VK_RETURN).Action);
            Assert.Equal(EditDeckAction.Mix, Key(deck, VK.VK_END).Action);
            var undone = Key(deck, VK.VK_ESCAPE);
            Assert.Equal((EditDeckAction.Mix, FlyoutEventKind.MixUndone, start), (undone.Action, undone.Mixed, undone.Color));
            // Edit mode's Escape (Dock.EscapeHeard) the same way: told to the dock, and nothing left to put back after.
            Assert.Equal(EditDeckAction.Mix, Key(deck, VK.VK_END).Action);
            Assert.True(deck.CancelMix());
            Assert.Equal((EditDeckAction.Mix, FlyoutEventKind.MixUndone, start), (told[^1].Action, told[^1].Mixed, told[^1].Color));
            Assert.False(deck.CancelMix());
            Assert.Equal(hue.Hit, deck.Focused);
        });
    }

    // --- §NEW-K22: the flyout closed from inside ---------------------------------------------------------------------

    /// <summary>
    /// §NEW-K22: the flyout closing while its window has the keys (Escape with them inside it: Dock.ClosePanel shows the bar with
    /// none open) leaves them on its entry on the bar, in the bar's window — till then on nothing, in whichever window Windows
    /// picked next, and Tab began at the bar's first entry or went elsewhere. Tab goes on from the entry.
    /// </summary>
    [UiFact]
    public void TheFlyoutClosedFromInsideLeavesTheKeysOnItsEntry()
    {
        WindowShots.OnHiddenDesktop("panel-keys-close", (gfx, instance) =>
        {
            using var deck = new EditDeck(gfx, instance, 0);
            var content = Countries("Switzerland", "Germany").Content;
            deck.Show(gfx, Still, Scale, Room(), EditDeckState.Plain, content, PanelPage.Karpo);
            var entry = new PanelHit(PanelHitKind.Nav, Page: PanelPage.Karpo);
            // Into the flyout by the keys: its window has them.
            for (var guard = 0; guard < 200 && (deck.Focused.IsNone || PanelLayout.OnBar(deck.Focused.Kind)); guard++)
            {
                _ = Key(deck, VK.VK_TAB);
            }
            Assert.False(PanelLayout.OnBar(deck.Focused.Kind));
            Assert.Equal(deck.FlyoutHwnd, TerraFX.Interop.Windows.Windows.GetFocus());
            // Closed, as the dock closes it.
            deck.Show(gfx, Still, Scale, Room(), EditDeckState.Plain, content);
            Assert.False(deck.FlyoutOpen);
            Assert.Equal(entry, deck.Focused);
            Assert.Equal(deck.Hwnd, TerraFX.Interop.Windows.Windows.GetFocus());
            // Tab goes on from it, to the entry after it.
            var along = deck.Layout!.Stops();
            Assert.Contains(entry, along);
            _ = Key(deck, VK.VK_TAB);
            Assert.Equal(along[(along.IndexOf(entry) + 1) % along.Count], deck.Focused);
            Assert.NotEqual(entry, deck.Focused);
        });
    }

    /// <summary>§NEW-K22: closed while another window has the keys (a press on the dim gave them to the bar being arranged), the edit bar takes none.</summary>
    [UiFact]
    public void TheFlyoutClosedFromOutsideTakesNoKeys()
    {
        WindowShots.OnHiddenDesktop("panel-keys-close-out", (gfx, instance) =>
        {
            using var deck = new EditDeck(gfx, instance, 0);
            var content = Countries("Switzerland", "Germany").Content;
            deck.Show(gfx, Still, Scale, Room(), EditDeckState.Plain, content, PanelPage.Karpo);
            for (var guard = 0; guard < 200 && (deck.Focused.IsNone || PanelLayout.OnBar(deck.Focused.Kind)); guard++)
            {
                _ = Key(deck, VK.VK_TAB);
            }
            Assert.False(PanelLayout.OnBar(deck.Focused.Kind));
            // The keys elsewhere on this thread: no window of the edit bar's has them.
            _ = TerraFX.Interop.Windows.Windows.SetFocus(HWND.NULL);
            deck.Show(gfx, Still, Scale, Room(), EditDeckState.Plain, content);
            Assert.True(deck.Focused.IsNone);
            Assert.NotEqual(deck.Hwnd, TerraFX.Interop.Windows.Windows.GetFocus());
        });
    }

    // --- §NEW-K23: a row removed ---------------------------------------------------------------------------------------

    /// <summary>A page of Public holidays — an expander of <paramref name="names"/>, each a row of two buttons (its colour, its Remove), and "Add a country" — over a switch.</summary>
    private static (SettingsContent Content, PanelRow Holidays) Countries(params string[] names)
    {
        List<FlyoutItem> kids = [.. names.Select((name, at) => new FlyoutItem(100 + ((uint)at * 10), name,
            Control: new FlyoutControl.Tools([new FlyoutTool(101 + ((uint)at * 10), "", "Colour"), new FlyoutTool(102 + ((uint)at * 10), "", "Remove")]))),
            new FlyoutItem(90, "Add a country")];
        var page = PanelRows.Page(PanelPage.Karpo, "", "", [new FlyoutItem(5, "Public holidays", Children: kids), new FlyoutItem(8, "Below", Control: new FlyoutControl.Toggle(true))]);
        return (new SettingsContent([page]), page.Rows[0]);
    }

    private static PanelLayout Shown((SettingsContent Content, PanelRow Holidays) page, bool open = true) =>
        new(new SettingsPanelTests.Words(), Scale, new PanelInput(0, page.Content, PanelPage.Karpo, open ? new HashSet<string> { page.Holidays.Key } : new HashSet<string>()), new Vector2(580 * Scale, 4000));

    private static PanelHit Button(PanelLayout layout, string name, int index) =>
        layout.Controls(layout.Blocks.SelectMany(block => block.Lines).Single(line => line.Row.Text == name)).Single(each => each.Hit.Kind == PanelHitKind.Tool && each.Hit.Index == index).Hit;

    /// <summary>
    /// §NEW-K23: the keys on a button of a row that is gone go to the same button of the row after it, which stands in its place;
    /// the last of its list's, to the one before it; with no such row left, to the head of what held it; with that gone too, to
    /// the nearest thing left on the page. A thing that was never shown hands them nowhere.
    /// </summary>
    [Fact]
    public void ARowGoneHandsTheKeysToTheRowInItsPlace()
    {
        var three = Shown(Countries("Switzerland", "Germany", "Austria"));
        // The middle one's Remove: Austria's, now in its place; its colour: Austria's colour.
        var middle = Shown(Countries("Switzerland", "Austria"));
        Assert.Equal(Button(middle, "Austria", 1), three.Heir(middle, Button(three, "Germany", 1)));
        Assert.Equal(Button(middle, "Austria", 0), three.Heir(middle, Button(three, "Germany", 0)));
        // The last one's: the one before it (not "Add a country", which has no such button).
        var last = Shown(Countries("Switzerland", "Germany"));
        Assert.Equal(Button(last, "Germany", 1), three.Heir(last, Button(three, "Austria", 1)));
        // The first one's: the one after it.
        var first = Shown(Countries("Germany", "Austria"));
        Assert.Equal(Button(first, "Germany", 1), three.Heir(first, Button(three, "Switzerland", 1)));
        // The only one's: its list's head.
        var one = Shown(Countries("Switzerland"));
        var none = Shown(Countries());
        var head = none.Controls(none.LineOf(Countries().Holidays.Key)!).Single().Hit;
        Assert.Equal(PanelHitKind.Head, head.Kind);
        Assert.Equal(head, one.Heir(none, Button(one, "Switzerland", 1)));
        // Its list shut over it: the head too.
        Assert.Equal(head, three.Heir(Shown(Countries("Switzerland", "Germany", "Austria"), open: false), Button(three, "Germany", 1)));
        // The whole of it gone: the nearest thing left.
        var bare = new PanelLayout(new SettingsPanelTests.Words(), Scale, new PanelInput(0, new SettingsContent([PanelRows.Page(PanelPage.Karpo, "", "", [new FlyoutItem(8, "Below", Control: new FlyoutControl.Toggle(true))])]), PanelPage.Karpo, new HashSet<string>()), new Vector2(580 * Scale, 4000));
        Assert.Equal(PanelHitKind.Toggle, three.Heir(bare, Button(three, "Germany", 1)).Kind);
        // Never shown: nowhere.
        Assert.True(three.Heir(middle, new PanelHit(PanelHitKind.Tool, 999, 1, Key: "Karpo/Nowhere")).IsNone);
    }

    /// <summary>
    /// §NEW-K23: Remove pressed by the keys, and the page shown without its row (as the dock shows it once it is removed): the
    /// keys are on the next row's Remove — till then on nothing, and Tab started over from the bar's first entry.
    /// </summary>
    [UiFact]
    public void ARowRemovedByTheKeysLeavesThemOnTheNextRow()
    {
        WindowShots.OnHiddenDesktop("panel-keys-removed", (gfx, instance) =>
        {
            using var deck = new EditDeck(gfx, instance, 0);
            var three = Countries("Switzerland", "Germany", "Austria");
            deck.Memory = new PanelMemory();
            deck.Memory.Show(PanelPage.Karpo);
            deck.Memory.Open([three.Holidays.Key]);
            deck.Show(gfx, Still, Scale, Room(), EditDeckState.Plain, three.Content, PanelPage.Karpo);
            var remove = Button(deck.Layout!, "Germany", 1);
            for (var guard = 0; guard < 200 && deck.Focused != remove; guard++)
            {
                _ = Key(deck, VK.VK_TAB);
            }
            Assert.Equal(remove, deck.Focused);
            var asked = Key(deck, VK.VK_RETURN);
            Assert.Equal((EditDeckAction.Act, remove.Id), (asked.Action, asked.Id));
            deck.Show(gfx, Still, Scale, Room(), EditDeckState.Plain, Countries("Switzerland", "Austria").Content, PanelPage.Karpo);
            var heir = Button(deck.Layout!, "Austria", 1);
            Assert.Equal(heir, deck.Focused);
            // Tab goes on from there.
            var stops = deck.Layout!.Stops();
            _ = Key(deck, VK.VK_TAB);
            Assert.Equal(stops[stops.IndexOf(heir) + 1], deck.Focused);
        });
    }

    // --- §NEW-K28: the arrows inside the flyout ------------------------------------------------------------------------

    /// <summary>
    /// §NEW-K28: inside the flyout Up and Down go from row to row and Left and Right along a row, no further; over the top of
    /// a page there is nothing (the deck hands the keys to its entry on the bar); the bar's own things are not the flyout's.
    /// </summary>
    [Fact]
    public void TheArrowsWalkAPageByWhereItsThingsStand()
    {
        var page = Shown(Countries("Switzerland", "Germany", "Austria"));
        var head = page.Controls(page.LineOf(Countries().Holidays.Key)!).Single().Hit;
        // Down a column of buttons, and back up it.
        Assert.Equal(Button(page, "Germany", 1), page.Toward(Button(page, "Switzerland", 1), FocusWay.Down));
        Assert.Equal(Button(page, "Austria", 0), page.Toward(Button(page, "Germany", 0), FocusWay.Down));
        Assert.Equal(Button(page, "Switzerland", 1), page.Toward(Button(page, "Germany", 1), FocusWay.Up));
        // Along a row, and no further: nothing of another row is "to the right" of its last.
        Assert.Equal(Button(page, "Germany", 0), page.Toward(Button(page, "Germany", 1), FocusWay.Left));
        Assert.Equal(Button(page, "Germany", 1), page.Toward(Button(page, "Germany", 0), FocusWay.Right));
        Assert.True(page.Toward(Button(page, "Germany", 1), FocusWay.Right).IsNone);
        // From the top of the page down to its foot, on nothing twice; and back up to the top, over which there is nothing.
        List<PanelHit> down = [head];
        while (page.Toward(down[^1], FocusWay.Down) is { IsNone: false } next)
        {
            Assert.DoesNotContain(next, down);
            down.Add(next);
        }
        Assert.Equal(PanelHitKind.Toggle, down[^1].Kind);
        Assert.Contains(down, hit => hit.Key == Button(page, "Germany", 1).Key);
        var up = down[^1];
        for (var guard = 0; guard < 50 && page.Toward(up, FocusWay.Up) is { IsNone: false } over; guard++)
        {
            up = over;
        }
        Assert.Equal(head, up);
        Assert.True(page.Toward(head, FocusWay.Up).IsNone);
        // Not the flyout's: nothing.
        Assert.True(page.Toward(new PanelHit(PanelHitKind.Done), FocusWay.Down).IsNone);
        Assert.True(page.Toward(PanelHit.None, FocusWay.Down).IsNone);
        Assert.True(page.Toward(new PanelHit(PanelHitKind.Tool, 999, 1, Key: "Karpo/Nowhere"), FocusWay.Down).IsNone);
    }

    /// <summary>
    /// §NEW-K28: inside a picker's body that scrolls Down walks its cells to the column's end, those out of its band too, and
    /// then leaves it for the row under; Up from that row comes back onto a cell its band shows.
    /// </summary>
    [Fact]
    public void TheArrowsWalkABodyThatScrollsToItsEnd()
    {
        var (content, picker, body) = Choices(60, chosen: 45);
        var layout = Laid(content, picker, body, 0);
        var shown = layout.PickerCells(layout.LineOf(body)!).Select(cell => cell.Hit).ToList();
        List<PanelHit> walked = [layout.Stops().First(stop => stop.Key == body)];
        while (layout.Toward(walked[^1], FocusWay.Down) is { IsNone: false } next && next.Key == body)
        {
            Assert.DoesNotContain(next, walked);
            walked.Add(next);
        }
        Assert.Contains(walked, hit => !shown.Contains(hit));
        var under = layout.Toward(walked[^1], FocusWay.Down);
        Assert.Equal(PanelHitKind.Toggle, under.Kind);
        Assert.Contains(layout.Toward(under, FocusWay.Up), shown);
    }

    /// <summary>
    /// §NEW-K28: Down from a page's entry comes into it (§575) and goes on down it; Up walks back to its top, and from there
    /// to the entry on the bar — till then the arrows did nothing inside a page.
    /// </summary>
    [UiFact]
    public void TheArrowsWalkAPageAndUpFromItsTopIsItsEntry()
    {
        WindowShots.OnHiddenDesktop("panel-keys-arrows", (gfx, instance) =>
        {
            using var deck = new EditDeck(gfx, instance, 0);
            deck.Show(gfx, Still, Scale, Room(), EditDeckState.Plain, Countries("Switzerland", "Germany").Content, PanelPage.Karpo);
            var entry = new PanelHit(PanelHitKind.Nav, Page: PanelPage.Karpo);
            for (var guard = 0; guard < 200 && deck.Focused != entry; guard++)
            {
                _ = Key(deck, VK.VK_TAB);
            }
            Assert.Equal(entry, deck.Focused);
            _ = Key(deck, VK.VK_DOWN);
            var first = deck.Focused;
            Assert.False(PanelLayout.OnBar(first.Kind));
            _ = Key(deck, VK.VK_DOWN);
            Assert.NotEqual(first, deck.Focused);
            Assert.False(PanelLayout.OnBar(deck.Focused.Kind));
            for (var guard = 0; guard < 50 && !PanelLayout.OnBar(deck.Focused.Kind); guard++)
            {
                _ = Key(deck, VK.VK_UP);
            }
            Assert.Equal(entry, deck.Focused);
            Assert.Equal(deck.Hwnd, TerraFX.Interop.Windows.Windows.GetFocus());
        });
    }
}
