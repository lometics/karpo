// keys: the to-do line's own keys where the list is long, or changes under them (docs\pending\keyboard.md):
//
//  - §NEW-K34: a key that acts, held down, acts once — a held Space ticks one task, not the one after and the one
//    after that; the arrows repeat as ever.
//  - §NEW-K35: the Space that clicks "Add a task" is not typed into it; in the box a space is a space.
//  - §NEW-K36: the row the keys come to in a list that scrolls is brought into sight; Home and End are the list's
//    first row and its last, and there already the folder's.
//  - §NEW-K37: the keys stay on their task when another comes in over it, and Delete deletes that task.
//  - §NEW-K39: Ctrl with Alt is AltGr, which types a letter: no shortcut of the box's.
//
// Each test has a notebook of its own in the run's isolated folder (NotebookTile.Stand), never the person's; the keys
// a test holds are its own (KeyState.Held). Needs Direct2D: KARPO_UI_TESTS=1.

using Karpo.Core;
using Karpo.Dock;
using Karpo.Tests.Edit;
using Karpo.Tests.Islands;
using TerraFX.Interop.DirectX;
using TerraFX.Interop.Windows;
using static Karpo.Tests.Folders.ListFormPictures;
using static Karpo.Tests.Islands.Offscreen;
using Edge = Karpo.Core.Edge;

namespace Karpo.Tests.Folders;

[Collection(NotebookLines.Collection)]
public sealed unsafe class TodoKeysTests
{
    private static readonly DateTimeOffset Monday = new(2026, 1, 5, 9, 0, 0, TimeSpan.FromHours(1));

    /// <summary>A notebook of its own for <paramref name="body"/>, the lines' while it runs.</summary>
    private static void WithBook(Action<Notebook> body)
    {
        var folder = Path.Combine(Isolation.Folder, "todo-keys", Guid.NewGuid().ToString("N"));
        using var book = new Notebook(folder);
        NotebookTile.Stand = book;
        try
        {
            body(book);
        }
        finally
        {
            NotebookTile.Stand = null;
        }
    }

    /// <summary>A list reading <paramref name="tasks"/> from its top (each new task stands at the top).</summary>
    private static string Listed(Notebook book, params string[] tasks)
    {
        var list = book.AddList("Order");
        foreach (var words in tasks.Reverse())
        {
            book.AddTask(list, words, Monday);
        }
        return list;
    }

    private static TileStyle Style(Look look) => FolderFlyout.StyleFor(1, look, FlyoutTheme.For(look));

    private static D2D_RECT_F Box(FolderPlan plan, int index) =>
        PopupPaint.Rect(0, 0, plan.Cards[index].right - plan.Cards[index].left, plan.Cards[index].bottom - plan.Cards[index].top);

    /// <summary>Paints the line once, as the folder would, so it knows where its rows stand.</summary>
    private static void Drawn(CellIsland line, D2D_RECT_F box, TileStyle style) =>
        Bitmap(box.right, box.bottom, dc => line.PaintOn(dc, box, style, WidgetSurface.List), _ => { });

    private static List<string> Open(TodoTile todo) => [.. todo.View.Open.Select(item => item.Text)];

    /// <summary><paramref name="body"/> with <paramref name="keys"/> held, and no others.</summary>
    private static void Holding(Func<int, bool> keys, Action body)
    {
        var held = KeyState.Held;
        KeyState.Held = keys;
        try
        {
            body();
        }
        finally
        {
            KeyState.Held = held;
        }
    }

    /// <summary>
    /// §NEW-K37: the keys on a task, and another comes in over it (typed on another device, read again from To Do): the
    /// keys are still on their task — a row further down — and Delete deletes it, not the task now at the place it
    /// had. Gone, the keys are on the row now in its place.
    /// </summary>
    [UiFact]
    public void TheKeysStayOnTheirTaskWhenAnotherComesInOverIt() =>
        OnStaThread(gfx => WithBook(book =>
        {
            var list = Listed(book, "A", "B", "C");
            var look = LookFor(dark: true);
            var style = Style(look);
            var folder = Folder(gfx, Line(ListKind.Todo));
            var todo = (TodoTile)folder.Tiles[0].Island;
            Drawn(todo, Box(Plan(folder, look, 1).Plan, 0), style);
            Holding(static _ => false, () =>
            {
                Assert.True(todo.KeyOn(VK.VK_DOWN, WidgetSurface.List));
                Assert.True(todo.KeyOn(VK.VK_DOWN, WidgetSurface.List));
                // On B. A task comes in at the top, and the folder draws the line again.
                book.AddTask(list, "New", Monday.AddMinutes(1));
                Assert.Equal(["New", "A", "B", "C"], Open(todo));
                Drawn(todo, Box(Plan(folder, look, 1).Plan, 0), style);
                Assert.True(todo.KeyOn(VK.VK_DELETE, WidgetSurface.List));
                Assert.Equal(["New", "A", "C"], Open(todo));
                // B gone, the keys are on the row now in its place: C.
                Assert.True(todo.KeyOn(VK.VK_DELETE, WidgetSurface.List));
                Assert.Equal(["New", "A"], Open(todo));

                // Not drawn in between either: the rows are read as they are when the key comes.
                Assert.True(todo.KeyOn(VK.VK_UP, WidgetSurface.List));
                book.AddTask(list, "Newer", Monday.AddMinutes(2));
                Assert.True(todo.KeyOn(VK.VK_DELETE, WidgetSurface.List));
                Assert.Equal(["Newer", "New"], Open(todo));
            });
            folder.Closed();
            folder.Dispose();
        }));

    /// <summary>
    /// §NEW-K36: in a list held shorter than its tasks, the row the keys come to is scrolled into sight, under the
    /// list's name and over "Add a task"; Home is the first task and End "Add a task", the last row — and there
    /// already, the key is the folder's, which goes on to its first line or its last.
    /// </summary>
    [UiFact]
    public void TheKeysBringTheirRowIntoSightAndHomeAndEndAreTheListsEnds() =>
        OnStaThread(gfx => WithBook(book =>
        {
            _ = Listed(book, [.. Enumerable.Range(0, 12).Select(index => $"Task {index}")]);
            var look = LookFor(dark: true);
            var style = Style(look);
            var folder = Folder(gfx, Line(ListKind.Todo, line => line.Height = LineHeight.Exactly(12)));
            var todo = (TodoTile)folder.Tiles[0].Island;
            var box = Box(Plan(folder, look, 1).Plan, 0);
            Assert.True(todo.Scrolled(box, style, WidgetSurface.List).Scrolls);
            Drawn(todo, box, style);

            // Where task `index` stands in the line now, and the window the tasks show through.
            (float Top, float Bottom, float From, float To) Seen(int index)
            {
                var laid = todo.Scrolled(box, style, WidgetSurface.List);
                var row = todo.LinePieces(laid.Moved, style).Single(piece => piece.Name == $"task {todo.View.Open[index].Id}").Box;
                return (row.top, row.bottom, box.top + laid.Head - style.Px(2), box.bottom - laid.Foot);
            }

            Holding(static _ => false, () =>
            {
                var last = Seen(9);
                Assert.True(last.Bottom > last.To + 0.5f, "the tenth task is in sight from the start: the list is too short to tell");
                for (var step = 0; step < 10; step++)
                {
                    Assert.True(todo.KeyOn(VK.VK_DOWN, WidgetSurface.List));
                }
                last = Seen(9);
                Assert.True(last.Top >= last.From - 0.5f && last.Bottom <= last.To + 0.5f, $"the row the keys are on, {last.Top} to {last.Bottom}, is out of the window {last.From} to {last.To}");

                // Home: the first task, scrolled back to; again, the folder's.
                Assert.True(todo.KeyOn(VK.VK_HOME, WidgetSurface.List));
                var first = Seen(0);
                Assert.True(first.Top >= first.From - 0.5f && first.Bottom <= first.To + 0.5f, "the first task is out of sight");
                Assert.False(todo.KeyOn(VK.VK_HOME, WidgetSurface.List));
                // Space ticks the row the keys are on: the first.
                var top = todo.View.Open[0];
                Assert.True(todo.KeyOn(VK.VK_SPACE, WidgetSurface.List));
                Assert.DoesNotContain(todo.View.Open, item => item.Id == top.Id);

                // End: "Add a task", the last row, where Space types; again, the folder's.
                Assert.True(todo.KeyOn(VK.VK_END, WidgetSurface.List));
                Assert.False(todo.KeyOn(VK.VK_END, WidgetSurface.List));
                Assert.True(todo.KeyOn(VK.VK_SPACE, WidgetSurface.List));
                Assert.True(todo.Adding);
            });
            folder.Closed();
            folder.Dispose();
        }));

    /// <summary>
    /// §NEW-K39: AltGr comes as Ctrl with Alt. On a Polish keyboard AltGr+A types ą: in a task's box it is typed after
    /// what is there — not taken as Ctrl+A, which chose everything for the letter to replace. Ctrl alone still is.
    /// </summary>
    [UiFact]
    public void AltGrTypesInATasksBox() =>
        OnStaThread(gfx => WithBook(book =>
        {
            _ = Listed(book, "A");
            var look = LookFor(dark: true);
            var style = Style(look);
            var folder = Folder(gfx, Line(ListKind.Todo));
            var todo = (TodoTile)folder.Tiles[0].Island;
            Drawn(todo, Box(Plan(folder, look, 1).Plan, 0), style);
            Holding(static _ => false, () => Assert.True(todo.KeyOn(VK.VK_RETURN, WidgetSurface.List)));
            Assert.True(todo.Adding);
            foreach (var typed in "Kawa")
            {
                Assert.True(todo.CharOn(typed, WidgetSurface.List));
            }
            // The key, then the letter it types.
            Holding(static key => key is VK.VK_CONTROL or VK.VK_MENU, () => Assert.True(todo.KeyOn('A', WidgetSurface.List)));
            Assert.True(todo.CharOn('ą', WidgetSurface.List));
            Assert.Equal("Kawaą", todo.Editor.Text);
            Holding(static key => key == VK.VK_CONTROL, () => Assert.True(todo.KeyOn('A', WidgetSurface.List)));
            Assert.True(todo.CharOn('x', WidgetSurface.List));
            Assert.Equal("x", todo.Editor.Text);
            folder.Closed();
            folder.Dispose();
        }));

    /// <summary>
    /// §NEW-K51: a task's box says where its caret was drawn, in the line's space, for the folder to put an IME's
    /// composition window there: in the line, further along as words are typed, and nowhere once the box has let the
    /// keys go. It said nothing, and the window opened at the folder's corner.
    /// </summary>
    [UiFact]
    public void ATasksBoxSaysWhereItsCaretStandsForAnIme() =>
        OnStaThread(gfx => WithBook(book =>
        {
            _ = Listed(book, "A");
            var look = LookFor(dark: true);
            var style = Style(look);
            var folder = Folder(gfx, Line(ListKind.Todo));
            var todo = (TodoTile)folder.Tiles[0].Island;
            var box = Box(Plan(folder, look, 1).Plan, 0);
            Drawn(todo, box, style);
            Assert.Null(todo.CaretOn);
            Holding(static _ => false, () => Assert.True(todo.KeyOn(VK.VK_RETURN, WidgetSurface.List)));
            Assert.True(todo.Adding);
            Drawn(todo, box, style);
            var empty = Assert.NotNull(todo.CaretOn);
            Assert.True(empty.left > box.left && empty.right < box.right, $"the caret at {empty.left} is not across the line, {box.left} to {box.right}");
            Assert.True(empty.top >= box.top && empty.bottom <= box.bottom && empty.bottom > empty.top, $"the caret from {empty.top} to {empty.bottom} is not in the line, {box.top} to {box.bottom}");
            foreach (var typed in "Kawa")
            {
                Assert.True(todo.CharOn(typed, WidgetSurface.List));
            }
            Drawn(todo, box, style);
            var after = Assert.NotNull(todo.CaretOn);
            Assert.True(after.left > empty.left);
            Assert.Equal(empty.top, after.top);
            todo.StopTypingOn();
            Assert.Null(todo.CaretOn);
            folder.Closed();
            folder.Dispose();
        }));

    /// <summary>
    /// In the open folder, every key as its window gets it. §NEW-K34: Space held on a task ticks it, once — its repeats
    /// tick nothing more — while a held arrow walks on. §NEW-K35: Space on "Add a task" types in it and is not typed
    /// itself, nor are its repeats; let go, a space in the box is a space, and a held one repeats.
    /// </summary>
    [UiFact]
    public void InTheFolderAHeldSpaceTicksOnceAndTheSpaceThatClicksIsNotTyped() =>
        WindowShots.OnHiddenDesktop("keys-todo-space", (gfx, instance) => WithBook(book =>
        {
            _ = Listed(book, "A", "B", "C");
            var folder = Folder(gfx, Line(ListKind.Todo));
            try
            {
                using var flyout = new FolderFlyout(gfx, instance, 0);
                flyout.Show(gfx, LookFor(dark: true) with { Animations = false }, 1f, new POINT { x = 1700, y = 1040 }, new RECT { right = 1920, bottom = 1040 }, Edge.Bottom, folder, FlyoutAlign.End);
                Assert.True(flyout.IsOpen);
                var todo = (TodoTile)folder.Tiles[0].Island;
                void Down(int key) => _ = flyout.Message(WM.WM_KEYDOWN, (WPARAM)(nuint)key, 0);
                // Bit 30: the key was down already, a repeat of a key held.
                void Again(int key) => _ = flyout.Message(WM.WM_KEYDOWN, (WPARAM)(nuint)key, (LPARAM)(nint)(1 << 30));
                void Up(int key) => _ = flyout.Message(WM.WM_KEYUP, (WPARAM)(nuint)key, 0);
                void Char(char typed) => _ = flyout.Message(WM.WM_CHAR, (WPARAM)(nuint)typed, 0);

                Holding(static _ => false, () =>
                {
                    flyout.TakeKeys();
                    Down(VK.VK_DOWN);
                    Up(VK.VK_DOWN);
                    // On A. Space, held: A is ticked, and nothing after it.
                    Down(VK.VK_SPACE);
                    Char(' ');
                    Assert.Equal(["B", "C"], Open(todo));
                    for (var repeat = 0; repeat < 4; repeat++)
                    {
                        Again(VK.VK_SPACE);
                        Char(' ');
                    }
                    Up(VK.VK_SPACE);
                    Assert.Equal(["B", "C"], Open(todo));
                    Assert.False(todo.CompletedOpen);
                    Assert.False(todo.TypingOn);

                    // The keys are on B, in A's place. Down, held: C, "Completed", "Add a task".
                    Down(VK.VK_DOWN);
                    Again(VK.VK_DOWN);
                    Again(VK.VK_DOWN);
                    Up(VK.VK_DOWN);
                    Down(VK.VK_SPACE);
                    Char(' ');
                    Assert.True(todo.Adding, "Space on \"Add a task\" did not start one");
                    Assert.Equal("", todo.Editor.Text);
                    Again(VK.VK_SPACE);
                    Char(' ');
                    Assert.Equal("", todo.Editor.Text);
                    Up(VK.VK_SPACE);

                    // In the box.
                    Char('a');
                    Down(VK.VK_SPACE);
                    Char(' ');
                    Again(VK.VK_SPACE);
                    Char(' ');
                    Up(VK.VK_SPACE);
                    Char('b');
                    Assert.Equal("a  b", todo.Editor.Text);
                });
                flyout.Hide();
            }
            finally
            {
                folder.Closed();
                folder.Dispose();
            }
        }));
}
