// Windows' word to go, for an update or a removal of the package, heard from the first moment of a start
// (docs\widgets.md §814).
//
// Windows asks every top-level window there is at that moment, once (WM_ENDSESSION with ENDSESSION_CLOSEAPP).
// Where it finds none that answers it waits 30 s, reports a hang and ends the process. The dock's host comes
// only after config.json, and answers only once the dock is made, which at sign-in may wait 20 s for Explorer;
// a guard waiting to start a dock again has no window at all. So this one, never shown, stands first and hears
// it for the whole process, and who can take the process down says so when it can (AnswerWith).

using System.Runtime.InteropServices;
using Karpo.Core;
using TerraFX.Interop.Windows;
using static TerraFX.Interop.Windows.Windows;

namespace Karpo.Dock;

/// <summary>A question put once and answered once, whichever comes first, it or the one who answers. One thread's.</summary>
internal sealed class ClosingAsked
{
    /// <summary>WM_ENDSESSION's lParam: the app is closed so that its files can be replaced or removed.</summary>
    private const nint EndSessionCloseApp = 0x1;

    private Action? answer;
    private bool answered;

    /// <summary>Windows has asked.</summary>
    public bool Asked { get; private set; }

    /// <summary>
    /// Whether a message is that question: the session "ends" for this app alone. Not the person's session ending,
    /// nor one called off (<paramref name="wParam"/> 0). Pure.
    /// </summary>
    public static bool Is(uint msg, WPARAM wParam, LPARAM lParam) =>
        msg == WM.WM_ENDSESSION && (nuint)wParam != 0 && ((nint)lParam & EndSessionCloseApp) != 0;

    public void Ask()
    {
        Asked = true;
        Answer();
    }

    /// <summary>Who takes the process down from now on; at once where Windows has asked already.</summary>
    public void AnswerWith(Action leave)
    {
        answer = leave;
        if (Asked)
        {
            Answer();
        }
    }

    private void Answer()
    {
        if (answered || answer is not { } leave)
        {
            return;
        }
        answered = true;
        leave();
    }
}

internal static unsafe class ClosingWatch
{
    private const string ClassName = "karpo.closing";

    public static ClosingAsked Question { get; } = new();

    /// <summary>The window made, on the thread that goes on to run the messages.</summary>
    public static HWND Start()
    {
        var instance = (HINSTANCE)(void*)GetModuleHandleW(null);
        HWND window;
        fixed (char* className = ClassName)
        {
            var type = new WNDCLASSW { lpfnWndProc = &Procedure, hInstance = instance, lpszClassName = className };
            _ = RegisterClassW(&type);
            window = CreateWindowExW(WS.WS_EX_TOOLWINDOW | WS.WS_EX_NOACTIVATE, className, null, WS.WS_POPUP, 0, 0, 0, 0, HWND.NULL, HMENU.NULL, instance, null);
        }
        if (window == HWND.NULL)
        {
            Troubles.Write($"start: no window for Windows to ask (error {GetLastError()}), so an update may have to end Karpo"); // not-ui: karpo.log
        }
        return window;
    }

    /// <summary>
    /// A wait on this thread in which Windows is still heard: what other programs send is answered, what is posted
    /// stays for the loop. True as soon as Windows has asked, false once <paramref name="wait"/> is over.
    /// </summary>
    public static bool Wait(TimeSpan wait)
    {
        var until = Environment.TickCount64 + (long)wait.TotalMilliseconds;
        while (!Question.Asked)
        {
            var left = until - Environment.TickCount64;
            if (left <= 0)
            {
                return false;
            }
            _ = MsgWaitForMultipleObjectsEx(0, null, (uint)left, QS.QS_SENDMESSAGE, MWMO.MWMO_INPUTAVAILABLE);
            MSG msg;
            // Sent messages are delivered inside the call; none is taken off the queue.
            _ = PeekMessageW(&msg, HWND.NULL, 0, 0, PM.PM_NOREMOVE | (QS.QS_SENDMESSAGE << 16));
        }
        return true;
    }

    [UnmanagedCallersOnly]
    private static LRESULT Procedure(HWND hwnd, uint msg, WPARAM wParam, LPARAM lParam)
    {
        try
        {
            if (ClosingAsked.Is(msg, wParam, lParam))
            {
                Question.Ask();
                return 0;
            }
        }
        catch (Exception error)
        {
            // Nothing may unwind into user32.
            Troubles.Report("Closing: Windows' word to go", error);
        }
        return Closing.Default(hwnd, msg, wParam, lParam);
    }
}
