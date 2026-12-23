// The mail widget's list line (Karpo.Dock\Pim\MailIsland.cs, docs\widgets.md §16): as tall as
// the messages it has to show, up to eight, over an inbox with unread mail and an empty one.
//
// The store is filled as a read of the accounts would fill it
// (MailStore.Answered), so no account is ever reached, and the clock is frozen
// so the times beside the senders do not move.

using Karpo.Accounts;
using Karpo.Core;
using Karpo.Dock;
using Karpo.Dock.Pim;
using Karpo.Tests.Folders;
using Karpo.Tests.Islands;

namespace Karpo.Tests.Pim;

public sealed unsafe class MailCardTests
{
    private static readonly DateTime Now = new(2026, 9, 26, 15, 0, 0);

    private static List<MailItem> Inbox() =>
    [
        new("1", "Sandra Gerber", "sandra@example.ch", "Lunch on Friday? The new place by the lake has a terrace", null, new DateTimeOffset(Now.AddMinutes(-4)), true),
        new("2", "GitHub", "noreply@github.com", "[karpo-app] CI passed on master", null, new DateTimeOffset(Now.AddMinutes(-52)), true),
        new("3", "Adrian Hager", "adrian.hager@buhlergroup.com", "Re: Quarterly review — slides attached", null, new DateTimeOffset(Now.AddHours(-3)), false),
        new("4", "Swiss International Air Lines", "news@swiss.com", "Your boarding pass for LX 1832", null, new DateTimeOffset(Now.AddDays(-1)), true),
        new("5", "Beat Hagenbuch", "beat@example.ch", "Photos", null, new DateTimeOffset(Now.AddDays(-3)), false),
    ];

    private static MailIsland Make(Gfx gfx, MailStore store)
    {
        var widget = ListKind.Mail.New();
        widget.Id = "mail";
        return new MailIsland(Config.IslandKey(null, widget.Id), widget, gfx, new Config(), store, () => Now);
    }

    private static List<MailItem> Linked() =>
        [.. Inbox().Select(message => message.Id == "3" ? message : message with { Link = $"https://outlook.office.com/mail/id/{message.Id}" })];

    private static System.Numerics.Vector2 Middle(TerraFX.Interop.DirectX.D2D_RECT_F box) => new((box.left + box.right) / 2, (box.top + box.bottom) / 2);

    /// <summary>
    /// Each message with a link is a row of its own (the user, 2026-10-11: "the emails in the email
    /// widget should be individually clickable / highligtable"): under the pointer it lights, a press
    /// on it lights pressed until the click, and the click is an app opening the folder forwards, which
    /// opens that message's link once. A message with none is no target, and does nothing.
    /// </summary>
    [UiFact]
    public void AMessageLightsAndItsClickOpensIt()
    {
        Offscreen.OnStaThread(gfx =>
        {
            using var store = new MailStore(new AccountSet([]));
            using var island = Make(gfx, store);
            var opened = new List<string>();
            island.Opened = opened.Add;
            var look = TestLooks.LookFor(dark: true);
            var style = FolderFlyout.StyleFor(1f, look, FlyoutTheme.For(look));
            store.Answered(Linked(), unread: 3);
            var box = PopupPaint.Rect(0, 0, 360, island.ListHeight(360, style));
            var pieces = ((ILinePieces)island).LinePieces(box, style);

            // The second message: lit under the pointer, pressed, then clicked.
            var at = Middle(Assert.Single(pieces, piece => piece.Name == "subject 1").Box);
            Assert.Equal(2, island.CardTarget(at, box, style, WidgetSurface.List));
            island.CardHover(at, box, style, WidgetSurface.List);
            Assert.Equal((2, 0), island.Lighted);
            Assert.False(island.CardPress(at, box, style, WidgetSurface.List), "the press stays the folder's, for its click");
            Assert.Equal((2, 2), island.Lighted);
            var action = island.Click(2);
            Assert.True(FolderFlyout.Forwards(action, ListWidgets.Of(ListKind.Mail).Act));
            Assert.Equal((2, 0), island.Lighted);
            Assert.Empty(opened);
            island.Open();
            island.Open();
            Assert.Equal(["https://outlook.office.com/mail/id/2"], opened);

            // A press let go elsewhere: the pointer leaving the row lets the press go.
            island.CardPress(at, box, style, WidgetSurface.List);
            island.CardHover(null, box, style, WidgetSurface.List);
            Assert.Equal((0, 0), island.Lighted);

            // The message with no link (the third) is read, not pressed.
            var unlinked = Middle(Assert.Single(pieces, piece => piece.Name == "sender 2").Box);
            Assert.Equal(0, island.CardTarget(unlinked, box, style, WidgetSurface.List));
            Assert.Equal(IslandView.None, island.Click(3).View);
            island.Open();
            Assert.Single(opened);
        });
    }

    /// <summary>
    /// The kit's header and items (§401): the messages' words where every name begins, under the header's
    /// title; how much is unread is the header's meta, at its end.
    /// </summary>
    [UiFact]
    public void TheMessagesStandWhereEveryNameBegins()
    {
        Offscreen.OnStaThread(gfx =>
        {
            using var store = new MailStore(new AccountSet([]));
            using var island = Make(gfx, store);
            var look = TestLooks.LookFor(dark: false);
            var style = FolderFlyout.StyleFor(1.5f, look, FlyoutTheme.For(look));
            store.Answered(Linked(), unread: 3);
            var width = FolderFlyout.ListWidth(style.Scale);
            var form = ListForm.Of(gfx, style);
            foreach (var height in new[] { island.ListHeight(width, style), LineRows.Px(3, style) })
            {
                var pieces = ((ILinePieces)island).LinePieces(PopupPaint.Rect(0, 0, width, height), style);
                var sender = Assert.Single(pieces, piece => piece.Name == "sender 0").Box;
                Assert.Equal(form.TextLeft, sender.left, 1);
                Assert.Equal(form.TextLeft, Assert.Single(pieces, piece => piece.Name == "title").Box.left, 1);
                var head = Assert.Single(pieces, piece => piece.Name == "head").Box;
                Assert.True(head.left > width / 2 && head.right <= width - form.Inset + 0.5f, $"the count at {head.left:0}..{head.right:0} of {width:0}");
            }
        });
    }

    // --- Unread (§NEW-D2) --------------------------------------------------------------------------

    /// <summary>The inbox as two accounts' are shown together: each message with its inbox's colour (MailStore.Shown).</summary>
    private static List<MailItem> TwoInboxes() => [.. Linked().Select((message, at) => message with { Colour = at % 2 == 0 ? "#0078D4" : "#038387" })];

    /// <summary>Message <paramref name="index"/>'s pieces, in the order they were laid out.</summary>
    private static List<LinePiece> Row(IReadOnlyList<LinePiece> pieces, int index) =>
        [.. pieces.Where(piece => piece.Name.EndsWith($" {index}", StringComparison.Ordinal))];

    /// <summary>
    /// §NEW-D2: an unread message is marked and a read one is not. The mark is a dot on its sender's line in the
    /// list's leading column, clear of its inbox's bar where several inboxes show, and it is the message's first
    /// piece and says "Unread": a row's name to a screen reader is its pieces' words in their order
    /// (FolderFlyout.StopNames). At 100 and 150 %, and at 225 % text.
    /// </summary>
    [Fact]
    public void AnUnreadMessageHasADotAndSaysSoFirst()
    {
        Offscreen.OnStaThread(gfx =>
        {
            using var store = new MailStore(new AccountSet([]));
            using var island = Make(gfx, store);
            foreach (var (scale, text) in new[] { (1f, 1f), (1.5f, 1f), (1f, 2.25f) })
            {
                var look = TestLooks.LookFor(dark: true, text);
                var style = FolderFlyout.StyleFor(scale, look, FlyoutTheme.For(look));
                var form = ListForm.Of(gfx, style);
                var width = FolderFlyout.ListWidth(scale);
                foreach (var several in new[] { false, true })
                {
                    var at = $"{scale * 100:0} %, text ×{text}, {(several ? "two inboxes" : "one inbox")}";
                    store.Answered(several ? TwoInboxes() : Linked(), unread: 3);
                    var pieces = ((ILinePieces)island).LinePieces(PopupPaint.Rect(0, 0, width, island.ListHeight(width, style)), style);
                    // The first, the second and the fourth are unread (Inbox).
                    Assert.Equal(["unread 0", "unread 1", "unread 3"], pieces.Where(piece => piece.Name.StartsWith("unread ", StringComparison.Ordinal)).Select(piece => piece.Name));
                    foreach (var index in new[] { 0, 1, 3 })
                    {
                        var row = Row(pieces, index);
                        Assert.Equal($"unread {index}", row[0].Name);
                        Assert.Equal(S.DockMailUnread, row[0].Text);
                        var dot = row[0].Box;
                        var sender = Assert.Single(row, piece => piece.Name == $"sender {index}").Box;
                        Assert.True(dot.right - dot.left >= 5 * scale && dot.top >= sender.top - 0.5f && dot.bottom <= sender.bottom + 0.5f,
                            $"{at}: the dot at {dot.top:0}..{dot.bottom:0}, {dot.right - dot.left:0} px across, its sender's line at {sender.top:0}..{sender.bottom:0}");
                        Assert.True(dot.left >= form.Inset - 0.5f && dot.right <= form.Inset + form.Icon + 0.5f,
                            $"{at}: the dot at {dot.left:0}..{dot.right:0}, the leading column at {form.Inset:0}..{form.Inset + form.Icon:0}");
                        if (several)
                        {
                            var bar = Assert.Single(row, piece => piece.Name == $"inbox {index}").Box;
                            Assert.True(dot.right < bar.left, $"{at}: the dot ends at {dot.right:0}, its inbox's bar begins at {bar.left:0}");
                        }
                    }
                }
            }
        });
    }

    /// <summary>
    /// §NEW-D2, as it is drawn: the dot is ink in the leading column on an unread message's sender's line, and a read
    /// message's part of that column is empty — what tells the two apart at a glance, where the sender's weight alone
    /// did not. Dark and light, at 100 and 150 %.
    /// </summary>
    [UiFact]
    public void OnlyAnUnreadMessagesLeadingColumnIsInked()
    {
        Offscreen.OnStaThread(gfx =>
        {
            using var store = new MailStore(new AccountSet([]));
            using var island = Make(gfx, store);
            store.Answered(Linked(), unread: 3);
            foreach (var dark in new[] { true, false })
            {
                foreach (var scale in new[] { 1f, 1.5f })
                {
                    var look = TestLooks.LookFor(dark);
                    var style = FolderFlyout.StyleFor(scale, look, FlyoutTheme.For(look));
                    var form = ListForm.Of(gfx, style);
                    var width = FolderFlyout.ListWidth(scale);
                    var height = island.ListHeight(width, style);
                    var box = PopupPaint.Rect(0, 0, width, height);
                    var pieces = ((ILinePieces)island).LinePieces(box, style);
                    Offscreen.Bitmap(width, height, dc => FolderFlyout.PaintContent(dc, island, box, style), bitmap =>
                    {
                        var (wide, tall) = ((uint)MathF.Ceiling(width), (uint)MathF.Ceiling(height));
                        for (var index = 0; index < 5; index++)
                        {
                            var row = Row(pieces, index);
                            var at = $"{(dark ? "dark" : "light")} at {scale * 100:0} %, message {index + 1}";
                            if (row[0].Name == $"unread {index}")
                            {
                                var middle = Middle(row[0].Box);
                                Assert.True(Offscreen.AlphaAt(bitmap, wide, tall, (int)middle.X, (int)middle.Y) > 200, $"{at}: no dot drawn at {middle.X:0}, {middle.Y:0}");
                                continue;
                            }
                            // Read: nothing in the leading column from its sender's line to its subject's.
                            var (top, bottom) = (row.Min(piece => piece.Box.top), row.Max(piece => piece.Box.bottom));
                            var inked = false;
                            for (var y = (int)top; y < (int)bottom && !inked; y++)
                            {
                                for (var x = (int)form.Inset; x < (int)(form.Inset + form.Icon) && !inked; x++)
                                {
                                    inked = Offscreen.AlphaAt(bitmap, wide, tall, x, y) > 24;
                                }
                            }
                            Assert.False(inked, $"{at}: a read message with ink in the leading column");
                        }
                    });
                }
            }
        });
    }

    /// <summary>
    /// The inbox's line with three unread of five, one inbox's and two inboxes' side by side, dark and light at 100
    /// and 150 %: mail-unread-&lt;dark|light&gt;-&lt;100|150&gt;.png (§NEW-D2).
    /// </summary>
    [UiFact]
    public void UnreadPictures()
    {
        Offscreen.OnStaThread(gfx =>
        {
            using var one = new MailStore(new AccountSet([]));
            using var two = new MailStore(new AccountSet([]));
            one.Answered(Linked(), unread: 3);
            two.Answered(TwoInboxes(), unread: 3);
            using var alone = Make(gfx, one);
            using var both = Make(gfx, two);
            foreach (var dark in new[] { true, false })
            {
                foreach (var scale in new[] { 1f, 1.5f })
                {
                    var look = TestLooks.LookFor(dark);
                    var style = FolderFlyout.StyleFor(scale, look, FlyoutTheme.For(look));
                    var pad = PopupPaint.Round(16 * scale);
                    var width = FolderFlyout.ListWidth(scale);
                    var height = alone.ListHeight(width, style);
                    Offscreen.Bitmap((2 * width) + (3 * pad), height + (2 * pad), dc =>
                    {
                        PopupPaint.Fill(dc, PopupPaint.Rect(0, 0, (2 * width) + (3 * pad), height + (2 * pad)), 0,
                            PopupPaint.Ink(dark ? Windows.UI.Color.FromArgb(255, 0x1C, 0x1C, 0x1C) : Windows.UI.Color.FromArgb(255, 0xE8, 0xE8, 0xE8)));
                        var x = pad;
                        foreach (var line in new[] { alone, both })
                        {
                            var plate = PopupPaint.Rect(x, pad, width, height);
                            PopupPaint.Fill(dc, plate, PopupPaint.Round(8 * scale), PopupPaint.Ink(style.Theme.Base));
                            var context = dc;
                            PopupPaint.Clipped(context, plate, PopupPaint.Round(8 * scale), () => Offscreen.Shifted(context, plate.left, plate.top, () =>
                                FolderFlyout.PaintContent(context, line, PopupPaint.Rect(0, 0, width, height), style)));
                            x += width + pad;
                        }
                    }, bitmap => Offscreen.Save(bitmap, Path.Combine(Offscreen.Pictures, $"mail-unread-{(dark ? "dark" : "light")}-{scale * 100:0}.png")));
                }
            }
        });
    }

    [Fact]
    public void AnInboxLineIsTallerWithMoreMessagesAndStopsAtEight()
    {
        Offscreen.OnStaThread(gfx =>
        {
            using var store = new MailStore(new AccountSet([]));
            using var island = Make(gfx, store);
            var look = TestLooks.LookFor(dark: true);
            var style = FolderFlyout.StyleFor(1f, look, FlyoutTheme.For(look));

            store.Answered([], unread: 0);
            var empty = island.ListHeight(360, style);
            store.Answered(Inbox(), unread: 3);
            var five = island.ListHeight(360, style);
            store.Answered([.. Enumerable.Range(0, 20).SelectMany(_ => Inbox())], unread: 3);
            var many = island.ListHeight(360, style);

            Assert.True(five > empty);
            Assert.True(many > five);
            store.Answered([.. Enumerable.Range(0, 2).SelectMany(_ => Inbox())], unread: 3);
            Assert.Equal(many, island.ListHeight(360, style));
        });
    }
}
