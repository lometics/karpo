// §NEW-I3: when a bar's tooltip comes and goes, as rules.
//
// A bar's tooltip came the moment the pointer crossed a button, flashed up before the window list that opens 80 ms
// later (PreviewHover), and stood on through a click, over what the click opened. Windows' taskbar, and §500 ("after
// Windows' hover time, as their buttons' are"), have it otherwise: the tip comes once the pointer has rested on the
// button, moves at once from one button to the next while one is up — or just went, the gap between two buttons
// crossed —, and goes with a press, not to come back for what was pressed until the pointer has been somewhere else.
//
// The rules hold what the wait is for and what a press sent away; the bar arms the timer and draws (DockWindow
// .ShowTooltip, Dock.cs), and a test holds them with a clock of its own.

namespace Karpo.Dock;

/// <summary>What <see cref="TipRest{T}"/> asks of the bar.</summary>
public enum TipAct
{
    /// <summary>Nothing changes: the wait runs on, or what was pressed has no tip yet.</summary>
    None,

    /// <summary>The tip shows now, in place of one that is up.</summary>
    Show,

    /// <summary>The wait begins: the timer is armed for Windows' hover time.</summary>
    Wait,

    /// <summary>No tip: one that is up goes, a wait is over.</summary>
    Hide,
}

/// <summary>The rules a bar's tooltip follows under the pointer (see the top of the file); <typeparamref name="T"/> is what a tip is of.</summary>
public sealed class TipRest<T>
    where T : struct, IEquatable<T>
{
    /// <summary>
    /// A tip gone this long or less is followed by the next at once: the gap between two buttons crossed, as Windows
    /// shows the next tool's tip without the first wait (its reshow time, a fifth of the double-click time: 100 ms).
    /// </summary>
    public const long AgainMs = 100;

    // What the wait is for, what a press sent away, what the pointer is on, and when a tip last went by the pointer.
    private T? waiting;
    private T? spent;
    private T? on;
    private long? goneAt;

    /// <summary>
    /// The pointer is on <paramref name="part"/> (null: on nothing with a tip), a tip up or not
    /// (<paramref name="shown"/>), at <paramref name="now"/> (ms): what the bar does.
    /// </summary>
    public TipAct Over(T? part, bool shown, long now)
    {
        on = part;
        if (part is not { } over)
        {
            waiting = null;
            spent = null;
            if (shown)
            {
                goneAt = now;
            }
            return TipAct.Hide;
        }
        if (spent is { } pressed)
        {
            if (pressed.Equals(over))
            {
                return TipAct.None;
            }
            spent = null;
        }
        if (shown || (goneAt is { } gone && now - gone <= AgainMs))
        {
            waiting = null;
            goneAt = null;
            return TipAct.Show;
        }
        if (waiting is { } due && due.Equals(over))
        {
            return TipAct.None;
        }
        waiting = over;
        return TipAct.Wait;
    }

    /// <summary>The wait is over with the pointer on <paramref name="part"/>: whether its tip shows — it is what was waited for.</summary>
    public bool Rested(T? part)
    {
        var due = waiting;
        waiting = null;
        return part is { } over && due is { } was && was.Equals(over);
    }

    /// <summary>A button went down: nothing waits, and what the pointer is on has no tip until it has been elsewhere.</summary>
    public void Pressed()
    {
        spent = on;
        waiting = null;
        goneAt = null;
    }

    /// <summary>Nothing waits: a list or a menu opened over the bar.</summary>
    public void Stop()
    {
        waiting = null;
        goneAt = null;
    }

    /// <summary>The pointer left the bar: nothing waits, and nothing is held against where it comes back to.</summary>
    public void Left()
    {
        Stop();
        spent = null;
        on = null;
    }
}
