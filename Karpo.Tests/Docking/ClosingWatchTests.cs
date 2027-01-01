// Windows' word to go, for an update or a removal (Karpo.Dock\ClosingWatch.cs, docs\widgets.md §814). Regression
// (2027-01-01): put while Karpo started it was heard by nobody, and Windows waited, reported a hang and ended it.

using System.Diagnostics;
using Karpo.Dock;
using TerraFX.Interop.Windows;
using static TerraFX.Interop.Windows.Windows;

namespace Karpo.Tests.Docking;

public sealed unsafe class ClosingWatchTests
{
    [Fact]
    public void AQuestionPutWhileKarpoStartsIsAnsweredOnceSomeoneCan()
    {
        var question = new ClosingAsked();
        var left = 0;
        question.Ask();
        Assert.True(question.Asked);
        question.AnswerWith(() => left++);
        question.Ask();
        Assert.Equal(1, left);
    }

    [Fact]
    public void AQuestionPutTwiceIsAnsweredOnce()
    {
        var question = new ClosingAsked();
        var left = 0;
        question.AnswerWith(() => left++);
        Assert.False(question.Asked);
        Assert.Equal(0, left);
        question.Ask();
        question.Ask();
        Assert.Equal(1, left);
    }

    [Theory]
    [InlineData(WM.WM_ENDSESSION, 1, 0x1L, true)] // as Windows sends it for an update or a removal
    [InlineData(WM.WM_ENDSESSION, 1, 0x40000001L, true)] // forced (ENDSESSION_CRITICAL)
    [InlineData(WM.WM_ENDSESSION, 0, 0x1L, false)] // called off: a program refused
    [InlineData(WM.WM_ENDSESSION, 1, 0x0L, false)] // the PC shuts down
    [InlineData(WM.WM_ENDSESSION, 1, 0x80000000L, false)] // the person signs out
    [InlineData(WM.WM_QUERYENDSESSION, 0, 0x1L, false)] // only asked whether it could
    [InlineData(WM.WM_CLOSE, 0, 0x1L, false)]
    public void OnlyTheEndOfThisAppIsTheQuestion(uint msg, int wParam, long lParam, bool expected) =>
        Assert.Equal(expected, ClosingAsked.Is(msg, (WPARAM)(nuint)wParam, (LPARAM)(nint)lParam));

    /// <summary>
    /// The guard between two restarts, and a start at sign-in before there is a taskbar: another program's question
    /// ends the wait at once, and a message posted meanwhile stays for the loop. A hidden window, on a thread of its own.
    /// </summary>
    [Fact]
    public void AWaitEndsAsSoonAsWindowsAsks()
    {
        var made = new ManualResetEventSlim();
        nint window = 0;
        var (over, asked, kept) = (true, false, false);
        var took = TimeSpan.Zero;
        var waiting = new Thread(() =>
        {
            window = ClosingWatch.Start();
            over = ClosingWatch.Wait(TimeSpan.FromMilliseconds(30));
            _ = PostMessageW((HWND)window, WM.WM_APP, 0, 0);
            made.Set();
            var since = Stopwatch.StartNew();
            asked = ClosingWatch.Wait(TimeSpan.FromMinutes(1));
            took = since.Elapsed;
            MSG msg;
            kept = PeekMessageW(&msg, (HWND)window, WM.WM_APP, WM.WM_APP, PM.PM_REMOVE);
            _ = DestroyWindow((HWND)window);
        });
        waiting.Start();
        Assert.True(made.Wait(TimeSpan.FromSeconds(20)));
        Assert.NotEqual(0, window);
        _ = SendMessageW((HWND)window, WM.WM_ENDSESSION, 1, 0x1);
        Assert.True(waiting.Join(TimeSpan.FromSeconds(20)));
        Assert.False(over);
        Assert.True(asked);
        Assert.True(kept);
        Assert.True(took < TimeSpan.FromSeconds(20), $"the wait took {took}");
    }
}
