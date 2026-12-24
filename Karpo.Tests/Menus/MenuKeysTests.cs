// menus: the keys in Karpo's menus (docs\pending\keyboard-menus.md, §NEW-K10 to §NEW-K19), each a bug a person met from the
// keyboard, on a desktop of the test's own (KARPO_UI_TESTS=1). The keys are sent as Windows sends them: a key down and,
// where it types, the character Windows makes of it after it (Program.cs translates every key), a repeat with bit 30 of
// its lParam. Held here:
//
//  - **Space acts once** (§NEW-K10). The Space that opens a line of text's level, gives a field's row the keys, or flips
//    or picks a row under a filter is not also typed into the field; pressed in a field it is typed. Among the letters
//    typed into a control's list it is one of them and picks nothing.
//  - **The Menu key and Shift+F10** (§NEW-K11) are a right click on the lit row where right clicks count (the overflows),
//    and say they were the keys'.
//  - **A list that scrolls** (§NEW-K12). Up and Down keep to its rows, a heading between them or not, and reach what
//    stands still over them only from the first; Home and End take the list to its top and its end; Left goes back
//    wherever the scroll stands.
//  - **Page Up and Page Down** (§NEW-K13) go a window's worth of rows, from a filter's field too.
//  - **A stepper in a mirrored menu** (§NEW-K14) steps by Left and Right the way its buttons stand.
//  - **Escape** (§NEW-K15) shuts a submenu a click opened before the menu.
//  - **A key held down** (§NEW-K16) acts once, but for the keys that move and a stepper's.
//  - **Delete on a toggle of a widget's list** (§NEW-K17) takes that toggle off, and is not handed on.
//  - **AltGr** (§NEW-K18) types its letter into a field; Ctrl alone is the shortcut.
//  - **Tab from a field** (§NEW-K19) goes round past the last row and the first.

using Karpo.Core;
using Karpo.Dock;
using Karpo.Tests.Edit;
using Karpo.Tests.Folders;
using Karpo.Tests.Islands;
using Karpo.Tests.Localization;
using TerraFX.Interop.Windows;

namespace Karpo.Tests.Menus;

[Collection(InLanguage.Collection)]
public sealed class MenuKeysTests
{
    private const float Scale = 1.5f;

    private static readonly RECT Work = new() { right = (int)(1920 * Scale), bottom = (int)(1040 * Scale) };

    private static readonly POINT Anchor = new() { x = Work.right / 3, y = Work.bottom };

    /// <summary>Bit 30 of a key's lParam: the key was down already, the repeat of a key held down.</summary>
    private static readonly LPARAM Repeat = (LPARAM)(nint)(1 << 30);

    /// <summary>A widget's menu, whose levels open in place; <paramref name="configures"/> false, a menu that cascades; <paramref name="work"/>, the room it has.</summary>
    private static Flyout Show(Gfx gfx, HINSTANCE instance, IReadOnlyList<FlyoutItem> items, bool configures = true, RECT? work = null)
    {
        var menu = new Flyout(gfx, instance, 0) { Configures = configures };
        var room = work ?? Work;
        menu.Show(gfx, AddListPictures.LookFor(true), Scale, items, FlyoutLayout.List, Anchor with { y = room.bottom }, room, Edge.Bottom, null);
        WindowShots.Settle();
        return menu;
    }

    private static FlyoutEvent Key(Flyout menu, int key, bool held = false) => menu.Message(WM.WM_KEYDOWN, (WPARAM)(nuint)key, held ? Repeat : default);

    /// <summary>Space as Windows sends it: the key down, then the character made of it, which follows whatever the key did; <paramref name="held"/>, a repeat. What the key did.</summary>
    private static FlyoutEvent Space(Flyout menu, bool held = false)
    {
        var did = Key(menu, VK.VK_SPACE, held);
        _ = menu.Message(WM.WM_CHAR, (WPARAM)(nuint)' ', held ? Repeat : default);
        return did;
    }

    private static void SpaceUp(Flyout menu) => _ = menu.Message(WM.WM_KEYUP, (WPARAM)(nuint)VK.VK_SPACE, default);

    /// <summary><paramref name="text"/> typed as Windows sends it: each letter's key down, then its character.</summary>
    private static void Typed(Flyout menu, string text)
    {
        foreach (var c in text)
        {
            if (c == ' ')
            {
                _ = Space(menu);
                SpaceUp(menu);
                continue;
            }
            _ = Key(menu, char.ToUpperInvariant(c));
            _ = menu.Message(WM.WM_CHAR, (WPARAM)(nuint)c, default);
        }
    }

    /// <summary>Down until the keys are on row <paramref name="id"/>.</summary>
    private static void KeysTo(Flyout menu, uint id)
    {
        for (var step = 0; step < 80 && menu.HotId != id; step++)
        {
            _ = Key(menu, VK.VK_DOWN);
        }
        Assert.Equal(id, menu.HotId);
    }

    /// <summary>A menu with a label's row, "Label  Home ›", opening a level of its field alone (§246).</summary>
    private static FlyoutItem[] Labelled(string text) =>
    [
        new(1, "Remove", Keys: MenuChord.Delete),
        new(2, "Label", Value: new FlyoutValue(text), Children: [new(20, "Label", Control: new FlyoutField(text, "Tokyo, Home, …", 40))]),
        new(3, "Settings"),
    ];

    private static uint Place(int at) => 1000 + (uint)at;

    private static IEnumerable<FlyoutItem> Places(int from, int to) =>
        Enumerable.Range(from, to - from + 1).Select(at => new FlyoutItem(Place(at), $"Place {at}", Stays: true));

    /// <summary>"Places ›", a level of thirty rows under two headings among them: long enough for a filter over it (§279) and to scroll under it.</summary>
    private static List<FlyoutItem> Long() =>
    [
        new(1, "Open"),
        new(2, "Places", Children: [.. Places(1, 10), new(0, "Further", Header: true), .. Places(11, 20), new(0, "Furthest", Header: true), .. Places(21, 30)]),
    ];

    /// <summary>The filter's field of the level shown (§279).</summary>
    private static uint FilterOf(Flyout menu) => menu.FieldShowing.Single(item => item.Control is FlyoutField).Id;

    /// <summary>
    /// §NEW-K10: Space on "Label ›" opened its level, the field's words selected, and its character was then typed over
    /// them: the label was a space. On a field's own row under the pointer likewise. Now the Space that opens is no text,
    /// however long it is held; pressed in the field, it is typed.
    /// </summary>
    [UiFact]
    public void ASpaceThatOpensALineOfTextIsNotTypedIntoIt()
    {
        WindowShots.OnHiddenDesktop("menu-keys-space-text", (gfx, instance) =>
        {
            using (var menu = Show(gfx, instance, Labelled("Home")))
            {
                KeysTo(menu, 2);
                Assert.Equal(default, Space(menu));
                var field = menu.FieldOf(20)!;
                Assert.Equal((1, 20u, "Home"), (menu.InlineDepth, menu.FieldKeys, field.Text));
                Assert.Equal((0, 4), (field.Editing.SelectionStart, field.Editing.SelectionLength));
                // Held on, its repeats are no text either.
                _ = Space(menu, held: true);
                _ = Space(menu, held: true);
                Assert.Equal((1, 20u, "Home"), (menu.InlineDepth, menu.FieldKeys, field.Text));
                SpaceUp(menu);
                // Pressed in the field, it is typed.
                _ = Key(menu, VK.VK_END);
                _ = Space(menu);
                SpaceUp(menu);
                Assert.Equal("Home ", field.Text);
            }

            // A field's own row under the pointer alone: Space gives it the keys and is not typed over its words.
            using var named = Show(gfx, instance, [new(1, "Open"), new(5, "Name", Control: new FlyoutField("Ann", "Name")), new(3, "Settings")]);
            named.PointTo(5);
            Assert.Equal((5u, 0u), (named.HotId!.Value, named.FieldKeys));
            _ = Space(named);
            SpaceUp(named);
            Assert.Equal((5u, "Ann"), (named.FieldKeys, named.FieldOf(5)!.Text));
        });
    }

    /// <summary>
    /// §NEW-K10: the Space still down from opening a menu (Space on the widget) was typed into the field the menu opened
    /// with, with every repeat. It is no text until it is let go.
    /// </summary>
    [UiFact]
    public void TheSpaceThatOpenedAMenuIsNotTypedIntoItsField()
    {
        WindowShots.OnHiddenDesktop("menu-keys-space-open", (gfx, instance) =>
        {
            KeyState.Held = key => key == VK.VK_SPACE;
            using var menu = Show(gfx, instance, [new(1, "Open"), new(5, "Name", Control: new FlyoutField("Ann", "Name"))]);
            // The field has the keys with no other key pressed (a click; a level that opens on its field).
            menu.PointTo(5);
            _ = menu.Click(5);
            Assert.Equal(5u, menu.FieldKeys);
            var field = menu.FieldOf(5)!;
            _ = Space(menu, held: true);
            _ = Space(menu, held: true);
            Assert.Equal("Ann", field.Text);
            KeyState.Held = null;
            SpaceUp(menu);
            _ = Key(menu, VK.VK_END);
            _ = Space(menu);
            Assert.Equal("Ann ", field.Text);
        });
    }

    /// <summary>
    /// §NEW-K10: Space on a switch of a list long enough for a filter (§279) flipped it, and its character then went to the
    /// filter, which took the keys and hid every row without a space in its words. Now it flips and nothing else; letters
    /// typed on a row still go to the filter, a space among them too.
    /// </summary>
    [UiFact]
    public void ASpaceThatFlipsARowUnderAFilterLeavesTheFilterAlone()
    {
        WindowShots.OnHiddenDesktop("menu-keys-space-filter", (gfx, instance) =>
        {
            List<FlyoutItem> items =
            [
                new(1, "Open"),
                new(2, "Icons", Children: [.. Enumerable.Range(0, 12).Select(at => new FlyoutItem(100 + (uint)at, $"Icon {at}", Control: new FlyoutControl.Toggle(true)))]),
            ];
            using var menu = Show(gfx, instance, items);
            _ = menu.Click(2);
            var filter = FilterOf(menu);
            Assert.Equal((1, filter), (menu.InlineDepth, menu.FieldKeys));
            _ = Key(menu, VK.VK_DOWN);
            Assert.Equal((100u, 0u), (menu.HotId!.Value, menu.FieldKeys));

            Assert.Equal(new FlyoutEvent(FlyoutEventKind.Adjust, 100), Space(menu));
            SpaceUp(menu);
            Assert.Equal((100u, 0u, ""), (menu.HotId!.Value, menu.FieldKeys, menu.FieldOf(filter)!.Text));
            Assert.Equal(12, menu.RowsShown.Count(row => row.Control is FlyoutControl.Toggle));

            Typed(menu, "icon 1");
            Assert.Equal((filter, "icon 1"), (menu.FieldKeys, menu.FieldOf(filter)!.Text));
            Assert.Equal(["Icon 1", "Icon 10", "Icon 11"], menu.RowsShown.Where(row => row.Control is FlyoutControl.Toggle).Select(row => row.Text));
        });
    }

    /// <summary>
    /// §NEW-K10, §521: in a control's list letters typed run together to the row they start, a space among them ("new m");
    /// but Space's key picked the lit row first, so no row of two words could be typed to. Now a Space among letters is
    /// one of them; with none typed it picks, and a list shown again starts with none.
    /// </summary>
    [UiFact]
    public void ASpaceAmongLettersTypedIntoAControlsListIsOneOfThem()
    {
        WindowShots.OnHiddenDesktop("menu-keys-space-jump", (gfx, instance) =>
        {
            string[] names = ["Alpha", "New Jersey", "New Mexico", "New York", "Omega"];
            List<FlyoutItem> choices = [.. names.Select((name, at) => new FlyoutItem(100 + (uint)at, name, Checked: at == 0, Stays: true))];
            var box = new RECT { left = 900, top = 240, right = 900 + 360, bottom = 240 + 48 };
            using var menu = new Flyout(gfx, instance, 0) { Configures = true };
            void Drop()
            {
                menu.Show(gfx, TestLooks.LookFor(true) with { Animations = false }, Scale, choices, FlyoutLayout.List, new POINT { x = box.left, y = box.bottom }, Work, Edge.Bottom, control: box);
                WindowShots.Settle();
            }

            Drop();
            // A space before any letter jumps nowhere (in a list no letter was ever typed into, it threw).
            _ = menu.Message(WM.WM_CHAR, (WPARAM)(nuint)' ', default);
            Assert.True(menu.IsOpen);
            Typed(menu, "new");
            Assert.Equal(101u, menu.HotId);
            Assert.Equal(default, Space(menu));
            SpaceUp(menu);
            Assert.True(menu.IsOpen);
            Assert.Equal(101u, menu.HotId);
            Typed(menu, "m");
            Assert.Equal(102u, menu.HotId);

            // Shown again, no letters are typed: Space picks the lit row, and its character jumps nowhere.
            menu.Hide();
            Drop();
            _ = Key(menu, VK.VK_DOWN);
            var lit = menu.HotId!.Value;
            Assert.Equal(new FlyoutEvent(FlyoutEventKind.Adjust, lit), Space(menu));
            Assert.Equal(lit, menu.HotId);
        });
    }

    /// <summary>
    /// §NEW-K11, §470: in a flyout that takes right clicks (the tray's overflow, "…", the status icons') the Menu key and
    /// Shift+F10 did nothing: an icon's menu could not be opened from the keys. They are a right click on the lit row,
    /// and say the keys asked, so what opens stands by the icon; nothing where no row is lit, right clicks do not count,
    /// the row opens a submenu, or the key is a repeat.
    /// </summary>
    [UiFact]
    public void TheMenuKeyAndShiftF10AreARightClickOnTheLitRow()
    {
        WindowShots.OnHiddenDesktop("menu-keys-context", (gfx, instance) =>
        {
            FlyoutItem[] icons = [new(2000, "Sync"), new(2001, "Chat"), new(2002, "More", Children: [new(2003, "Deep")])];
            Flyout Overflow(bool context = true)
            {
                var flyout = new Flyout(gfx, instance, 0) { ContextClicks = context };
                flyout.Show(gfx, AddListPictures.LookFor(true), Scale, icons, FlyoutLayout.List, Anchor, Work, Edge.Bottom, null);
                WindowShots.Settle();
                return flyout;
            }
            FlyoutEvent SystemKey(Flyout flyout, int key) => flyout.Message(WM.WM_SYSKEYDOWN, (WPARAM)(nuint)key, default);

            using (var menu = Overflow())
            {
                // No row lit: nothing.
                Assert.Equal(default, Key(menu, VK.VK_APPS));
                Assert.True(menu.IsOpen);
                KeysTo(menu, 2000);
                // A repeat of the key that opened it: nothing.
                Assert.Equal(default, Key(menu, VK.VK_APPS, held: true));
                Assert.True(menu.IsOpen);
                Assert.Equal(new FlyoutEvent(FlyoutEventKind.Context, 2000, ByKeys: true), Key(menu, VK.VK_APPS));
                Assert.False(menu.IsOpen);
            }
            using (var menu = Overflow())
            {
                KeysTo(menu, 2001);
                // F10 alone is no menu key.
                Assert.Equal(default, SystemKey(menu, VK.VK_F10));
                Assert.True(menu.IsOpen);
                KeyState.Held = key => key == VK.VK_SHIFT;
                Assert.Equal(new FlyoutEvent(FlyoutEventKind.Context, 2001, ByKeys: true), SystemKey(menu, VK.VK_F10));
                KeyState.Held = null;
                Assert.False(menu.IsOpen);
            }
            using (var menu = Overflow())
            {
                // A row that opens a submenu has no menu of its own, as for the right click.
                KeysTo(menu, 2002);
                Assert.Equal(default, Key(menu, VK.VK_APPS));
                Assert.True(menu.IsOpen);
            }
            using (var menu = Overflow(context: false))
            {
                // A menu that takes no right clicks takes no Menu key.
                KeysTo(menu, 2000);
                Assert.Equal(default, Key(menu, VK.VK_APPS));
                Assert.True(menu.IsOpen);
            }
        });
    }

    /// <summary>
    /// §NEW-K12: what stands still over a list that scrolls (its level's head, its filter) goes with the scroll among the
    /// rows' places, so Up took it for the row above: from the first row under a heading the keys jumped to the field,
    /// the rows above never reached; from the field Down went to a row hidden under it. And Home lit the head without
    /// the list going to its top, and Left on a row whose place the head's had come to moved up a row instead of
    /// going back. Now Up and Down keep to the rows and reach the field only from the first; Home and End take the
    /// list with them; Left goes back.
    /// </summary>
    [UiFact]
    public void UpAndDownKeepToTheRowsOfAListThatScrolls()
    {
        WindowShots.OnHiddenDesktop("menu-keys-scrolled", (gfx, instance) =>
        {
            using var menu = Show(gfx, instance, Long());
            _ = menu.Click(2);
            var filter = FilterOf(menu);
            Assert.Equal(filter, menu.FieldKeys);
            // Where everything stands unscrolled: the rows' own places, and the head's and the field's over them.
            var laid = menu.RowsLaid.ToDictionary(row => row.Item.Id);
            var top = laid[Place(1)].Y;

            // Down the whole list a row at a time, the list scrolling under its head and its field.
            for (var at = 1; at <= 30; at++)
            {
                _ = Key(menu, VK.VK_DOWN);
                Assert.True((Place(at), 0u) == (menu.HotId!.Value, menu.FieldKeys), $"Down to Place {at} went to {menu.HotId}, the field's keys {menu.FieldKeys}");
            }
            Assert.True(menu.Scrolls[0] > 0);
            _ = Key(menu, VK.VK_DOWN);
            Assert.Equal(Place(30), menu.HotId);

            // And back up it: the row over each, a heading between them or not, never the field standing still over them.
            for (var at = 29; at >= 1; at--)
            {
                _ = Key(menu, VK.VK_UP);
                Assert.True((Place(at), 0u) == (menu.HotId!.Value, menu.FieldKeys), $"Up from Place {at + 1} went to {menu.HotId}, the field's keys {menu.FieldKeys}");
            }
            // From the first row the field, and from it the head.
            _ = Key(menu, VK.VK_UP);
            Assert.Equal(filter, menu.FieldKeys);
            _ = Key(menu, VK.VK_UP);
            Assert.Equal((Flyout.InlineBackId, 0u), (menu.HotId!.Value, menu.FieldKeys));

            // A row lit half under the field, as the wheel leaves one: by place alone the field is the nearer one above it
            // (the arithmetic that sent the keys there); Up is the row over it still.
            KeysTo(menu, Place(15));
            menu.ScrollForTest(laid[Place(15)].Y - top + (laid[Place(15)].H / 2));
            var scrolled = menu.RowsLaid.ToDictionary(row => row.Item.Id);
            var (toField, toRow) = (scrolled[Place(15)].Y - scrolled[filter].Y, scrolled[Place(15)].Y - scrolled[Place(14)].Y);
            Assert.True(toField >= 1 && toField < toRow, $"the field {toField} px over the lit row, the row above {toRow} px");
            _ = Key(menu, VK.VK_UP);
            Assert.Equal((Place(14), 0u), (menu.HotId!.Value, menu.FieldKeys));

            // From the field over a list the wheel scrolled, Down is the first row in sight, not the one all but hidden under it.
            menu.PointTo(filter);
            _ = menu.Click(filter);
            Assert.Equal(filter, menu.FieldKeys);
            menu.ScrollForTest(laid[Place(12)].Y - top + (laid[Place(12)].H * 3 / 4));
            _ = Key(menu, VK.VK_DOWN);
            Assert.Equal((Place(13), 0u), (menu.HotId!.Value, menu.FieldKeys));

            // End and Home: the last row with the list at its end, the head with the list at its top.
            _ = Key(menu, VK.VK_END);
            Assert.Equal(Place(30), menu.HotId);
            Assert.Equal(menu.ContentHeight - menu.ShownHeight, menu.Scrolls[0], 1f);
            _ = Key(menu, VK.VK_HOME);
            Assert.Equal((Flyout.InlineBackId, 0f), (menu.HotId!.Value, menu.Scrolls[0]));

            // Left goes back from a row, the list scrolled so far that the head's place is a row's.
            KeysTo(menu, Place(20));
            menu.ScrollForTest(laid[Place(16)].Y - laid[Flyout.InlineBackId].Y);
            scrolled = menu.RowsLaid.ToDictionary(row => row.Item.Id);
            Assert.Equal(scrolled[Place(16)].Y, scrolled[Flyout.InlineBackId].Y);
            Assert.Equal(1, menu.InlineDepth);
            _ = Key(menu, VK.VK_LEFT);
            Assert.Equal(0, menu.InlineDepth);
        });
    }

    /// <summary>
    /// §NEW-K13, §470: Page Up and Page Down did nothing in a menu, however long: a list of hundreds was walked a row at a
    /// time. They go a window's worth of rows — the last row the rows' room holds counted from the one left —, to the
    /// list's end and back to its first row, from a filter's field too, and on while held; in a menu with nothing
    /// standing still likewise.
    /// </summary>
    [UiFact]
    public void PageUpAndPageDownGoAWindowsWorthOfRows()
    {
        WindowShots.OnHiddenDesktop("menu-keys-page", (gfx, instance) =>
        {
            using (var menu = Show(gfx, instance, Long()))
            {
                _ = menu.Click(2);
                var filter = FilterOf(menu);
                var laid = menu.RowsLaid.Where(row => row.Item.Id >= Place(1) && row.Item.Id <= Place(30)).ToDictionary(row => row.Item.Id);
                // The rows' room under what stands still, and a row's height: a window's worth is the rows from one's top to
                // another's foot that the room holds, and no fewer than it holds but for a row or a heading at its end.
                var room = menu.ShownHeight - laid[Place(1)].Y;
                var slot = laid[Place(2)].Y - laid[Place(1)].Y;
                void AWindow(uint from, uint to, uint end)
                {
                    var span = MathF.Abs(laid[to].Y - laid[from].Y) + laid[to].H;
                    Assert.True(to != from && span <= room + 4 && (to == end || span > room - (3 * slot)), $"Place {from - 1000} to {to - 1000}: {span} px of {room}");
                }

                // From the filter's field: the last of the first window of rows, which takes the keys.
                Assert.Equal(filter, menu.FieldKeys);
                _ = Key(menu, VK.VK_NEXT);
                var at = menu.HotId!.Value;
                Assert.Equal(0u, menu.FieldKeys);
                AWindow(Place(1), at, Place(30));
                Assert.True(at > Place(3), $"a window of rows is more than three: {at}");
                // On a window at a time, a held key too, to the last row, where it stays.
                for (var held = false; at != Place(30); held = true)
                {
                    _ = Key(menu, VK.VK_NEXT, held);
                    var next = menu.HotId!.Value;
                    Assert.True(next > at);
                    AWindow(at, next, Place(30));
                    at = next;
                }
                _ = Key(menu, VK.VK_NEXT);
                Assert.Equal(Place(30), menu.HotId);
                // And back, to the first row, then the field.
                while (at != Place(1))
                {
                    _ = Key(menu, VK.VK_PRIOR);
                    var next = menu.HotId!.Value;
                    Assert.True(next < at && menu.FieldKeys == 0);
                    AWindow(at, next, Place(1));
                    at = next;
                }
                _ = Key(menu, VK.VK_PRIOR);
                Assert.Equal(filter, menu.FieldKeys);
            }

            // A menu of plain rows longer than its room, nothing standing still: the same.
            List<FlyoutItem> rows = [.. Enumerable.Range(1, 40).Select(at => new FlyoutItem(Place(at), $"Place {at}"))];
            var low = Work with { bottom = (int)(420 * Scale) };
            using var plain = Show(gfx, instance, rows, configures: false, work: low);
            Assert.True(plain.ContentHeight > plain.ShownHeight, "the plain menu scrolls");
            _ = Key(plain, VK.VK_NEXT);
            Assert.Equal(Place(1), plain.HotId);
            _ = Key(plain, VK.VK_NEXT);
            var second = plain.HotId!.Value;
            Assert.True(second > Place(3), $"a window of rows is more than three: {second}");
            for (var step = 0; step < 40 && plain.HotId != Place(40); step++)
            {
                _ = Key(plain, VK.VK_NEXT);
            }
            Assert.Equal(Place(40), plain.HotId);
            Assert.True(plain.Scrolls[0] > 0);
            _ = Key(plain, VK.VK_PRIOR);
            Assert.True(plain.HotId < Place(37), $"a window back from the last row: {plain.HotId}");
            for (var step = 0; step < 40 && plain.HotId != Place(1); step++)
            {
                _ = Key(plain, VK.VK_PRIOR);
            }
            Assert.Equal(Place(1), plain.HotId);
            Assert.True(plain.Scrolls[0] < 24, $"back at its top: {plain.Scrolls[0]}");
        });
    }

    /// <summary>A stepper's row: "Size  − 3 +", its buttons commands 51 and 52; <paramref name="half"/>, an AM/PM switch besides.</summary>
    private static List<FlyoutItem> Stepped(bool half = false) =>
    [
        new(1, "Open"),
        new(4, "Remove", Keys: MenuChord.Delete),
        new(5, "Size", Control: new FlyoutControl.Stepper("3", 51, 52, true, true, "Smaller", "Larger")),
        new(6, "Sound", Control: new FlyoutControl.Toggle(true)),
        .. half ? [new FlyoutItem(7, "Half", Control: new FlyoutControl.Stepper("AM", 71, 71, true, true, "AM", "PM", Switch: true))] : Array.Empty<FlyoutItem>(),
    ];

    /// <summary>
    /// §NEW-K14: a mirrored menu turns a stepper's buttons, "−" on the right, but Left still stepped down: the key pointed at
    /// "+" and took one off. Left and Right step the way the buttons stand, as the segments go; "−" and "+" mean fewer
    /// and more in every language.
    /// </summary>
    [UiFact]
    public void LeftAndRightStepAStepperTheWayItsButtonsStand()
    {
        WindowShots.OnHiddenDesktop("menu-keys-stepper", (gfx, instance) =>
        {
            var fewer = new FlyoutEvent(FlyoutEventKind.Adjust, 51);
            var more = new FlyoutEvent(FlyoutEventKind.Adjust, 52);
            using (var menu = Show(gfx, instance, Stepped()))
            {
                KeysTo(menu, 5);
                Assert.True(menu.StepperButton(5, more: false)!.Value.x < menu.StepperButton(5, more: true)!.Value.x);
                Assert.Equal((fewer, more), (Key(menu, VK.VK_LEFT), Key(menu, VK.VK_RIGHT)));
                Assert.Equal((fewer, more), (Key(menu, VK.VK_SUBTRACT), Key(menu, VK.VK_ADD)));
            }
            using var speaking = InLanguage.Use("ar");
            using var turned = Show(gfx, instance, Stepped());
            KeysTo(turned, 5);
            Assert.True(turned.StepperButton(5, more: false)!.Value.x > turned.StepperButton(5, more: true)!.Value.x);
            Assert.Equal((more, fewer), (Key(turned, VK.VK_LEFT), Key(turned, VK.VK_RIGHT)));
            Assert.Equal((fewer, more), (Key(turned, VK.VK_SUBTRACT), Key(turned, VK.VK_ADD)));
            Assert.Equal((fewer, more), (Key(turned, VK.VK_OEM_MINUS), Key(turned, VK.VK_OEM_PLUS)));
        });
    }

    /// <summary>
    /// §NEW-K15, §246: Escape shuts a submenu before the menu, but with one a click had opened — the keys still on the
    /// menu's own rows — it shut the whole menu. It shuts the submenu, the keys on the row that opened it; the next
    /// Escape closes the menu.
    /// </summary>
    [UiFact]
    public void EscapeShutsASubmenuAClickOpenedBeforeTheMenu()
    {
        WindowShots.OnHiddenDesktop("menu-keys-escape", (gfx, instance) =>
        {
            List<FlyoutItem> items = [new(1, "Open"), new(3, "View", Children: [new(31, "Large"), new(32, "Small", Children: [new(321, "Tiny")])])];
            using var menu = Show(gfx, instance, items, configures: false);
            _ = menu.Click(3);
            WindowShots.Settle();
            Assert.Equal(2, menu.OpenPanels.Count);
            Assert.Equal(default, Key(menu, VK.VK_ESCAPE));
            Assert.True(menu.IsOpen);
            Assert.Equal((1, 3u), (menu.OpenPanels.Count, menu.HotId!.Value));

            // Two deep, each opened by a click: the deepest first.
            _ = menu.Click(3);
            WindowShots.Settle();
            _ = menu.Click(32);
            WindowShots.Settle();
            Assert.Equal(3, menu.OpenPanels.Count);
            _ = Key(menu, VK.VK_ESCAPE);
            Assert.Equal(2, menu.OpenPanels.Count);
            _ = Key(menu, VK.VK_ESCAPE);
            Assert.Single(menu.OpenPanels);
            Assert.True(menu.IsOpen);
            Assert.Equal(FlyoutEventKind.Dismissed, Key(menu, VK.VK_ESCAPE).Kind);
            Assert.False(menu.IsOpen);
        });
    }

    /// <summary>
    /// §NEW-K16: a menu took every repeat of a key held down as a press of its own: Enter held a moment too long on a
    /// widget opened its menu and picked its first row; held on "Label ›" it opened the field, kept it and opened it again;
    /// Delete held ran on to the next thing. A key held acts once — and is not handed on —, but for the keys that move
    /// and a stepper's, which go on; a switch (AM/PM) is flipped once.
    /// </summary>
    [UiFact]
    public void AKeyHeldDownActsOnce()
    {
        WindowShots.OnHiddenDesktop("menu-keys-held", (gfx, instance) =>
        {
            using (var menu = Show(gfx, instance, Stepped(half: true)))
            {
                // What the menu stands over takes Delete and Ctrl+C, as edit mode's selection does (EditKeys.OfTheSelection).
                List<int> passed = [];
                menu.PassesKey = key =>
                {
                    passed.Add(key);
                    return key is VK.VK_DELETE or 'C';
                };
                // The arrows go on while held.
                _ = Key(menu, VK.VK_DOWN);
                Assert.Equal(1u, menu.HotId);
                // Enter and Space still down from before: nothing is picked.
                Assert.Equal(default, Key(menu, VK.VK_RETURN, held: true));
                Assert.Equal(default, Space(menu, held: true));
                Assert.True(menu.IsOpen);
                _ = Key(menu, VK.VK_DOWN, held: true);
                _ = Key(menu, VK.VK_DOWN, held: true);
                Assert.Equal(5u, menu.HotId);
                // A stepper steps on; Delete, a row's shortcut, and a key of what the menu stands over do not.
                Assert.Equal(new FlyoutEvent(FlyoutEventKind.Adjust, 52), Key(menu, VK.VK_RIGHT, held: true));
                Assert.Equal(new FlyoutEvent(FlyoutEventKind.Adjust, 52), Key(menu, VK.VK_ADD, held: true));
                Assert.Equal(default, Key(menu, VK.VK_DELETE, held: true));
                Assert.Equal(default, Key(menu, 'C', held: true));
                Assert.DoesNotContain(VK.VK_DELETE, passed);
                Assert.DoesNotContain((int)'C', passed);
                Assert.True(menu.IsOpen);
                // A switch flips once, by Space and by an arrow alike.
                _ = Key(menu, VK.VK_DOWN);
                Assert.Equal(new FlyoutEvent(FlyoutEventKind.Adjust, 6), Key(menu, VK.VK_SPACE));
                Assert.Equal(default, Key(menu, VK.VK_SPACE, held: true));
                _ = Key(menu, VK.VK_DOWN);
                Assert.Equal(new FlyoutEvent(FlyoutEventKind.Adjust, 71), Key(menu, VK.VK_RIGHT));
                Assert.Equal(default, Key(menu, VK.VK_RIGHT, held: true));
                // Escape held does not run on through the menu; pressed, it closes it.
                Assert.Equal(default, Key(menu, VK.VK_ESCAPE, held: true));
                Assert.True(menu.IsOpen);
                Assert.Equal(new FlyoutEvent(FlyoutEventKind.Invoke, 4), Key(menu, VK.VK_DELETE));
            }

            // Enter held on a line of text's row opens its level once: its repeats neither keep the field nor open it again.
            using var labelled = Show(gfx, instance, Labelled("Home"));
            KeysTo(labelled, 2);
            _ = Key(labelled, VK.VK_RETURN);
            Assert.Equal((1, 20u), (labelled.InlineDepth, labelled.FieldKeys));
            _ = Key(labelled, VK.VK_RETURN, held: true);
            Assert.Equal((1, 20u), (labelled.InlineDepth, labelled.FieldKeys));
            _ = Key(labelled, VK.VK_RETURN, held: true);
            Assert.Equal((1, 20u), (labelled.InlineDepth, labelled.FieldKeys));
            // A letter held in the field is typed on, as anywhere.
            _ = Key(labelled, VK.VK_END);
            _ = Key(labelled, VK.VK_BACK, held: true);
            _ = Key(labelled, VK.VK_BACK, held: true);
            Assert.Equal("Ho", labelled.FieldOf(20)!.Text);
            _ = Key(labelled, VK.VK_RETURN);
            Assert.Equal(0, labelled.InlineDepth);
        });
    }

    /// <summary>A toggles line's menu rows (OptionMenu.OrderedList): two toggles shown, each a row with its grip and its remove button.</summary>
    private static (List<FlyoutItem> Rows, List<OptionPick> Picks) TogglesMenu()
    {
        var toggles = Enum.GetValues<ListKind>().Select(kind => kind.New()).First(item => item.Info?.Options == WidgetOptionsKind.Toggles);
        toggles.Toggles = new TogglesOptions { Shown = [Toggles.All[1].Toggle, Toggles.All[0].Toggle] };
        List<OptionPick> picks = [];
        return (OptionMenu.Rows(OptionRows.Of(toggles), picks), picks);
    }

    /// <summary>
    /// §NEW-K17: the remove button of a toggle in a widget's list had no key, so Delete on its row went past the menu to
    /// what it stood over — in edit mode the selected widget, which was removed whole. Delete is the button's key, as on
    /// a folder's face, and its tooltip says so.
    /// </summary>
    [Fact]
    public void ATogglesRemoveButtonHasDeleteForItsKey()
    {
        var (rows, picks) = TogglesMenu();
        var listed = rows.Where(row => row.Reorder == OptionMenu.ListGroup).ToList();
        Assert.Equal(2, listed.Count);
        foreach (var row in listed)
        {
            var remove = Assert.IsType<FlyoutControl.Tools>(row.Control).Buttons[1];
            Assert.Equal((S.SettingsWidgetTogglesRemove, OptionPickKind.Flip), (remove.Name, OptionMenu.PickOf(picks, remove.Id)!.Kind));
            Assert.Equal(MenuChord.Delete, remove.Keys);
            Assert.Equal(MenuChord.Delete.Tip(S.SettingsWidgetTogglesRemove), remove.Tip);
        }
    }

    /// <summary>§NEW-K17 on a real menu: Delete on a toggle's row is its remove button; the menu stays, and nothing is handed on.</summary>
    [UiFact]
    public void DeleteOnATogglesRowTakesThatToggleOff()
    {
        WindowShots.OnHiddenDesktop("menu-keys-toggle-delete", (gfx, instance) =>
        {
            var (rows, _) = TogglesMenu();
            var first = rows.First(row => row.Reorder == OptionMenu.ListGroup);
            var remove = ((FlyoutControl.Tools)first.Control!).Buttons[1];
            using var menu = Show(gfx, instance, rows);
            // In edit mode Delete is the selection's: handed on, it removes the widget the menu stands over.
            var passed = false;
            menu.PassesKey = key => key == VK.VK_DELETE && (passed = true);
            KeysTo(menu, first.Id);
            Assert.Equal(new FlyoutEvent(FlyoutEventKind.Adjust, remove.Id), Key(menu, VK.VK_DELETE));
            Assert.True(menu.IsOpen);
            Assert.False(passed);
        });
    }

    /// <summary>
    /// §NEW-K18: a field took Ctrl with a letter for a shortcut with Alt down too, which is AltGr: on a Polish keyboard
    /// AltGr+A, which types ą, first selected everything, and ą replaced it (AltGr+X cut, AltGr+V pasted). With Alt down
    /// no letter is a shortcut; Ctrl alone still is.
    /// </summary>
    [UiFact]
    public void AltGrTypesItsLetterIntoAField()
    {
        WindowShots.OnHiddenDesktop("menu-keys-altgr", (gfx, instance) =>
        {
            using var menu = Show(gfx, instance, Labelled("Home"));
            _ = menu.Click(2);
            var field = menu.FieldOf(20)!;
            Assert.Equal(20u, menu.FieldKeys);
            _ = Key(menu, VK.VK_END);
            // AltGr is Ctrl and Alt down together.
            KeyState.Held = key => key is VK.VK_CONTROL or VK.VK_MENU;
            _ = Key(menu, 'A');
            _ = menu.Message(WM.WM_CHAR, (WPARAM)(nuint)'ą', default);
            _ = Key(menu, 'X');
            _ = menu.Message(WM.WM_CHAR, (WPARAM)(nuint)'ź', default);
            Assert.Equal("Homeąź", field.Text);
            // Ctrl alone: Ctrl+A selects it all, and what is typed next replaces it.
            KeyState.Held = key => key == VK.VK_CONTROL;
            _ = Key(menu, 'A');
            KeyState.Held = null;
            Assert.Equal((0, 6), (field.Editing.SelectionStart, field.Editing.SelectionLength));
            _ = Key(menu, 'Z');
            _ = menu.Message(WM.WM_CHAR, (WPARAM)(nuint)'z', default);
            Assert.Equal("z", field.Text);
        });
    }

    /// <summary>
    /// §NEW-K19: Tab goes round a menu's rows, but from a field on the last row it stopped, and Shift+Tab from one on the
    /// first: the keys stayed in the field. From a field too they go round; Up and Down stop at the ends as before.
    /// </summary>
    [UiFact]
    public void TabFromAFieldGoesRoundPastTheEnds()
    {
        WindowShots.OnHiddenDesktop("menu-keys-tab", (gfx, instance) =>
        {
            using (var menu = Show(gfx, instance, [new(1, "Open"), new(3, "Settings"), new(5, "Name", Control: new FlyoutField("Ann", "Name"))]))
            {
                KeysTo(menu, 5);
                Assert.Equal(5u, menu.FieldKeys);
                // Down stops at the last row.
                _ = Key(menu, VK.VK_DOWN);
                Assert.Equal(5u, menu.FieldKeys);
                _ = Key(menu, VK.VK_TAB);
                Assert.Equal((1u, 0u), (menu.HotId!.Value, menu.FieldKeys));
                // And back round onto it, by Shift+Tab from the first row, as before.
                KeyState.Held = key => key == VK.VK_SHIFT;
                _ = Key(menu, VK.VK_TAB);
                Assert.Equal(5u, menu.FieldKeys);
                // Shift+Tab in the field: the row before it.
                _ = Key(menu, VK.VK_TAB);
                KeyState.Held = null;
                Assert.Equal((3u, 0u), (menu.HotId!.Value, menu.FieldKeys));
            }

            using var first = Show(gfx, instance, [new(5, "Name", Control: new FlyoutField("Ann", "Name")), new(1, "Open"), new(3, "Settings")]);
            _ = first.Click(5);
            Assert.Equal(5u, first.FieldKeys);
            _ = Key(first, VK.VK_UP);
            Assert.Equal(5u, first.FieldKeys);
            KeyState.Held = key => key == VK.VK_SHIFT;
            _ = Key(first, VK.VK_TAB);
            KeyState.Held = null;
            Assert.Equal((3u, 0u), (first.HotId!.Value, first.FieldKeys));
        });
    }
}
