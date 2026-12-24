// narrator: what an open folder tells a screen reader (Accessibility\Uia.cs, §471). The folder is a pane of
// its lines, in the order the keys walk them; a line is a group named by its widget, and its stops (LineFocus)
// are its buttons — each named by its tooltip where it has one, else by what it says (its pieces, ILinePieces),
// else by its line. A line the keys stop at whole (one that walks its own keys, or has no targets) is one
// button itself. The stop the keys are on is the focused element, and UI Automation is told as they move, so
// Narrator follows a folder's keys as it follows the bar's and a menu's. Pressed by a screen reader, a stop is
// what Enter on it is (posted as the key, so it goes the keys' one way); focused, the keys go onto it.
//
// §NEW-U3: a line that walks its own keys is one stop, and what its keys are on inside it (a day, a task, a
// network, a switch) is an element under that stop while they are on it — the focused one, so each press of an
// arrow is said. The line says what it is where that takes more than a name (CellIsland.OwnKeyedSaid: a switch's
// state, a task ticked, a day's date in full); else it is named as a stop is.
//
// §NEW-U8: a line is called as a bar's cell is (Dock.Uia.cs) — why this PC hasn't got it, else its tooltip's first
// line (a pin its app, the battery its charge), the rest its help — and one with no tooltip by its widget and what
// it shows that is no stop's (a clock's time, an alarm's), so every line says which it is and what it reads. A stop
// that is more than a button says so (CellIsland.StopSaid: a switch and where it stands, a slider and its level, set
// by a screen reader as the keys step it); and only words name anything — never an icon font's glyph or a plate's style.
//
// Not while the folder is arranged: edit mode's keys walk the lines whole, and the tree is the lines alone.

using System.Numerics;
using TerraFX.Interop.DirectX;
using TerraFX.Interop.Windows;
using static TerraFX.Interop.Windows.Windows;

namespace Karpo.Dock;

public sealed unsafe partial class FolderFlyout
{
    // narrator: an element's id is its line's place plus one, shifted, and its stop's place plus one under it (0: the
    // line whole) — the same for the same stop while the folder shows, and within UI Automation's 24 bits.
    private const int LineShift = 12;
    private const int StopMask = (1 << LineShift) - 1;

    /// <summary>narrator: the element id of stop <paramref name="stop"/> (-1: the line whole) of line <paramref name="line"/>.</summary>
    private static int UiaId(int line, int stop) => ((line + 1) << LineShift) | (stop + 1);

    // §NEW-U3: what a line's own keys are on has the line's id, this bit, and its target's low bits under it: another
    // element as the keys move, the same one while they stay.
    private const int OwnBit = 1 << 23;

    /// <summary>§NEW-U3: the element id of what line <paramref name="line"/>'s own keys are on, target <paramref name="target"/> (0: nothing in particular).</summary>
    private static int OwnId(int line, int target) => OwnBit | ((line + 1) << LineShift) | (target & StopMask);

    /// <summary>narrator: the folder's elements come from it (see the top of the file); its window's, as it shows.</summary>
    private void RegisterUia() => Uia.Register(host.Hwnd, new FolderAccess(this));

    /// <summary>narrator: the keys moved: a screen reader listening is told where they are now.</summary>
    private void UiaFocusMoved()
    {
        if (keyboard && host.Hwnd != HWND.NULL)
        {
            Uia.FocusMoved(host.Hwnd);
        }
    }

    /// <summary>Tests: the tree a screen reader is given now.</summary>
    internal UiaTree UiaTreeNow() => new FolderAccess(this).Build();

    /// <summary>Tests: what a screen reader asks of element <paramref name="id"/>, done.</summary>
    internal void UiaActNow(UiaAct act, int id, double value = 0) => new FolderAccess(this).Act(act, id, value);

    /// <summary>
    /// narrator: what each of <paramref name="stops"/> of line <paramref name="index"/> is called: its tooltip, else
    /// what the line says inside it, else the line's widget.
    /// </summary>
    private List<string> StopNames(int index, List<FocusPart> stops)
    {
        var line = (CellIsland)tiles[index].Island;
        var names = stops.Select(_ => line.Info.Title).ToList();
        if (StopSpace(index) is not { } at)
        {
            return names;
        }
        try
        {
            var pieces = PiecesOf(at);
            for (var stop = 0; stop < stops.Count; stop++)
            {
                if (stops[stop].Target != 0 && PartName(at, stops[stop], pieces) is { } said)
                {
                    names[stop] = said;
                }
            }
        }
        catch (Exception error) when (error is not OutOfMemoryException)
        {
            Console.Error.WriteLine($"Karpo: a folder's {line.Info.Id} stop names failed: {error.Message}");
        }
        return names;
    }

    /// <summary>narrator: what the line says, piece by piece, in its content (ILinePieces); nothing for a line that has no pieces.</summary>
    private static IReadOnlyList<LinePiece> PiecesOf((CellIsland Line, D2D_RECT_F Box, TileStyle Style) at)
    {
        var laid = at.Line.Scrolled(at.Box, at.Style, WidgetSurface.List);
        return at.Line is ILinePieces pieced ? pieced.LinePieces(laid.Scrolls ? laid.Still : laid.Box, at.Style) : [];
    }

    /// <summary>
    /// §NEW-U8: whether <paramref name="piece"/> says words a screen reader can say: not a plate other pieces stand on
    /// (its text is its style's name), and not an icon font's glyph alone (the private use area's).
    /// </summary>
    internal static bool Speakable(LinePiece piece) =>
        !piece.Behind && piece.Text.Any(c => !char.IsWhiteSpace(c) && c is < '\uE000' or > '\uF8FF');

    // §NEW-U8: the most a line says of itself in its name: pieces, and characters.
    private const int MostPieces = 8;
    private const int MostSaid = 240;

    /// <summary>
    /// §NEW-U8: what line <paramref name="index"/> is called, and its help. As a bar's cell: why this PC hasn't got
    /// it, else its tooltip's first line, the rest the help. With no tooltip: a row the folder draws itself by the
    /// name drawn on it; a card by its widget, then what it shows that is no stop's — a clock's time, an alarm's, a
    /// heading — the first few. Its widget alone for a card that walks its own keys (what it holds is said as they
    /// walk it, §NEW-U3).
    /// </summary>
    private (string Name, string? Help) LineSaid(int index, List<FocusPart> stops)
    {
        var island = tiles[index].Island;
        var title = island.Info.Title;
        try
        {
            var at = StopSpace(index);
            var (first, rest) = Dock.Lines((island as CellIsland)?.UnavailableOn(at?.Style.Screen ?? Screen()) ?? island.Tooltip(0));
            return first.Length > 0 ? (first, rest)
                : at is not { } space ? (DrawsOwnCard(index) ? title : IslandEdits.Header(tiles[index].Cell.Island), null)
                : (space.Line.WalksItsOwnKeys ? title : LineName(title, PiecesOf(space), stops), null);
        }
        catch (Exception error) when (error is not OutOfMemoryException)
        {
            Console.Error.WriteLine($"Karpo: a folder's {island.Info.Id} name failed: {error.Message}");
            return (title, null);
        }
    }

    /// <summary>§NEW-U8: <paramref name="title"/>, then the words of <paramref name="pieces"/> standing in none of <paramref name="stops"/>, each once (pure, for a test).</summary>
    internal static string LineName(string title, IReadOnlyList<LinePiece> pieces, List<FocusPart> stops)
    {
        var said = new List<string> { title };
        var length = 0;
        foreach (var piece in pieces)
        {
            var words = piece.Text.Trim();
            var middle = new Vector2((piece.Box.left + piece.Box.right) / 2, (piece.Box.top + piece.Box.bottom) / 2);
            if (!Speakable(piece) || said.Contains(words, StringComparer.OrdinalIgnoreCase) || stops.Exists(stop => LineRows.Inside(stop.Box, middle)))
            {
                continue;
            }
            if (said.Count > MostPieces || length + words.Length > MostSaid)
            {
                break;
            }
            said.Add(words);
            length += words.Length;
        }
        return Dock.Listed(said);
    }

    /// <summary>§NEW-U8: what target <paramref name="target"/> of <paramref name="line"/> says it is (CellIsland.StopSaid); null for a button, and for a line that fails at it.</summary>
    private UiaNode? StopSaid(IIsland line, int target)
    {
        try
        {
            return (line as CellIsland)?.StopSaid(target, Screen());
        }
        catch (Exception error) when (error is not OutOfMemoryException)
        {
            Console.Error.WriteLine($"Karpo: a folder's {line.Info.Id} stop {target} was not said: {error.Message}");
            return null;
        }
    }

    /// <summary>narrator: what <paramref name="part"/> of a line is called: its tooltip, else what the line says inside it; null for neither.</summary>
    private static string? PartName((CellIsland Line, D2D_RECT_F Box, TileStyle Style) at, FocusPart part, IReadOnlyList<LinePiece> pieces)
    {
        var shown = LineFocus.Shown(at.Line, part, at.Box, at.Style, WidgetSurface.List);
        var middle = new Vector2((shown.left + shown.right) / 2, (shown.top + shown.bottom) / 2);
        if (at.Line.TipOn(middle, at.Box, at.Style, WidgetSurface.List) is { Text.Length: > 0 } tip)
        {
            return tip.Text;
        }
        // §NEW-U8: its words, never a glyph's character or a plate's style.
        var said = pieces
            .Where(piece => Speakable(piece) && LineRows.Inside(part.Box, new Vector2((piece.Box.left + piece.Box.right) / 2, (piece.Box.top + piece.Box.bottom) / 2)))
            .Select(piece => piece.Text.Trim())
            .Distinct(StringComparer.Ordinal)
            .ToList();
        return said.Count > 0 ? string.Join(", ", said) : null;
    }

    /// <summary>
    /// §NEW-U3: what the own keys of line <paramref name="index"/> are on, as an element standing in
    /// <paramref name="whole"/> (its stop's place, where its own is not found): said by the line (CellIsland.OwnKeyedSaid),
    /// else named as a stop is. Null while the keys are not on that line's own, or on nothing in it that has a name.
    /// </summary>
    private UiaNode? OwnKeyedNode(int index, RECT whole)
    {
        if (index != focused || OwnKeyed() is not { } line || StopSpace(index) is not { } at)
        {
            return null;
        }
        try
        {
            var target = line.OwnKeyedTarget ?? 0;
            var said = line.OwnKeyedSaid();
            if (said is null && target == 0)
            {
                return null;
            }
            var part = LineFocus.Part(line, target, at.Box, at.Style, WidgetSurface.List);
            if (said is null)
            {
                if (part is not { } found || PartName(at, found, PiecesOf(at)) is not { } name)
                {
                    return null;
                }
                said = new UiaNode(0, name, UiaRole.Button, default) { Pattern = UiaPattern.Invoke };
            }
            var bounds = part is { } stands && CardOnScreen(PartOnPanel(index, stands)) is var box && box.right > box.left && box.bottom > box.top ? box : whole;
            return said with { Id = OwnId(index, target), Bounds = bounds, Focusable = true };
        }
        catch (Exception error) when (error is not OutOfMemoryException)
        {
            Console.Error.WriteLine($"Karpo: a folder's {line.Info.Id} own keys' place was not said: {error.Message}");
            return null;
        }
    }

    /// <summary>narrator: the folder's tree, and what a screen reader asks of its stops (see the top of the file).</summary>
    private sealed class FolderAccess(FolderFlyout flyout) : IUiaSource
    {
        public UiaTree Build()
        {
            if (!flyout.IsOpen || flyout.plan is not { } shown)
            {
                return UiaTree.Empty("Karpo", UiaRole.Pane);
            }
            var lines = new List<UiaNode>();
            var focusedId = -1;
            foreach (var index in flyout.Order().Where(index => index >= 0 && index < flyout.tiles.Count && index < shown.Cards.Count))
            {
                var island = flyout.tiles[index].Island;
                var card = flyout.CardOnScreen(shown.Cards[index]);
                var stops = flyout.StopsOf(index);
                // §NEW-U8: called by what it says of itself.
                var (called, help) = flyout.LineSaid(index, stops);
                if (stops.Count == 0)
                {
                    // §NEW-U3: what its own keys are on, under it. §NEW-U8: a line that is a switch says so.
                    var inside = flyout.OwnKeyedNode(index, card);
                    var whole = (flyout.editing ? null : flyout.StopSaid(island, 0)) ?? new UiaNode(0, called, UiaRole.Button, default) { Pattern = UiaPattern.Invoke, Help = help };
                    lines.Add(whole with { Id = UiaId(index, -1), Bounds = card, Focusable = true, Children = inside is null ? [] : [inside] });
                    focusedId = index == flyout.focused ? inside?.Id ?? UiaId(index, -1) : focusedId;
                    continue;
                }
                var buttons = new List<UiaNode>();
                var names = flyout.StopNames(index, stops);
                for (var stop = 0; stop < stops.Count; stop++)
                {
                    var bounds = flyout.CardOnScreen(flyout.PartOnPanel(index, stops[stop]));
                    // §NEW-U3: what the line's own keys are on, under its own stop (target 0).
                    var inside = stops[stop].Target == 0 ? flyout.OwnKeyedNode(index, bounds) : null;
                    // §NEW-U8: a stop that is more than a button named as it reads says what it is.
                    var said = (stops[stop].Target != 0 ? flyout.StopSaid(island, stops[stop].Target) : null)
                        ?? new UiaNode(0, names[stop], UiaRole.Button, default) { Pattern = UiaPattern.Invoke };
                    buttons.Add(said with { Id = UiaId(index, stop), Bounds = bounds, Focusable = true, Children = inside is null ? [] : [inside] });
                    if (index == flyout.focused && flyout.KeyPart?.Target == stops[stop].Target)
                    {
                        focusedId = inside?.Id ?? UiaId(index, stop);
                    }
                }
                lines.Add(new UiaNode(UiaId(index, -1), called, UiaRole.Group, card) { Help = help, Children = buttons });
            }
            var name = flyout.folder?.Info.Title is { Length: > 0 } title ? title : "Karpo";
            return new UiaTree(new UiaNode(0, name, UiaRole.Pane, flyout.host.PanelOnScreen) { Children = lines, AutomationId = "Karpo.Folder" }, focusedId);
        }

        public void Act(UiaAct act, int id, double value)
        {
            var own = (id & OwnBit) != 0;
            var (index, stop) = (((id & ~OwnBit) >> LineShift) - 1, (id & StopMask) - 1);
            if (!flyout.IsOpen || flyout.editing || index < 0 || index >= flyout.tiles.Count
                || act is not (UiaAct.Invoke or UiaAct.Focus or UiaAct.Toggle or UiaAct.SetValue))
            {
                return;
            }
            var stops = flyout.StopsOf(index);
            if (act == UiaAct.SetValue)
            {
                // §NEW-U8: a slider set by a screen reader is stepped there from where it stands, as the keys step it.
                if (!own && stop >= 0 && stop < stops.Count && flyout.tiles[index].Island is CellIsland sliding
                    && flyout.StopSaid(sliding, stops[stop].Target) is { Range: { SmallChange: > 0 } range })
                {
                    var steps = (int)Math.Round((Math.Clamp(value, range.Minimum, range.Maximum) - range.Value) / range.SmallChange);
                    if (steps != 0)
                    {
                        _ = sliding.CardStep(stops[stop].Target, steps, flyout.Screen());
                    }
                }
                return;
            }
            // §NEW-U3: what a line's own keys are on is reached on its own stop (target 0, or the line whole).
            stop = own ? stops.FindIndex(each => each.Target == 0) : stop;
            flyout.KeysTo(index, stop >= 0 && stop < stops.Count ? stops[stop] : null);
            flyout.keyboard = true;
            flyout.ShowStates();
            flyout.UiaFocusMoved();
            // §NEW-U3: pressed only while the line's keys are still on it — they are the only way onto another.
            if (own && (flyout.tiles[index].Island is not CellIsland { WalksItsOwnKeys: true } line || OwnId(index, line.OwnKeyedTarget ?? 0) != id))
            {
                return;
            }
            if (act != UiaAct.Focus)
            {
                // Pressed as the keys press it: Enter (Space for a switch or a tick among a line's own), down and up,
                // through the folder's own way.
                var key = own && act == UiaAct.Toggle ? VK.VK_SPACE : VK.VK_RETURN;
                _ = PostMessageW(flyout.host.Hwnd, WM.WM_KEYDOWN, (nuint)key, 0);
                _ = PostMessageW(flyout.host.Hwnd, WM.WM_KEYUP, (nuint)key, unchecked((nint)0xC0000001));
            }
        }
    }
}
