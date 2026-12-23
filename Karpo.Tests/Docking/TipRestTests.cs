// §NEW-I3: when a bar's tooltip comes and goes (Karpo.Dock\TipRest.cs), against a clock of the test's own.
//
// It came the moment the pointer crossed a button, flashed before the window list and stood on through a click.
// It waits for the pointer's rest now (Windows' hover time, the bar's timer), moves at once from one button to the
// next while one is up or just went, and a press sends it away until the pointer has been somewhere else.
//
// Pure: no windows, no compositor, no real time.

using Karpo.Dock;

namespace Karpo.Tests.Docking;

public sealed class TipRestTests
{
    /// <summary>A bar as the dock drives the rules: what its tooltip says (0 for none), and whether its timer is armed.</summary>
    private sealed class Bar
    {
        private readonly TipRest<int> rules = new();
        private int? on;

        public int Shown { get; private set; }

        public bool Armed { get; private set; }

        public long Now { get; set; }

        /// <summary>The pointer onto button <paramref name="part"/>, or off them all (null).</summary>
        public void Point(int? part)
        {
            on = part;
            switch (rules.Over(part, Shown != 0, Now))
            {
                case TipAct.Show:
                    Armed = false;
                    Shown = part!.Value;
                    break;
                case TipAct.Wait:
                    Armed = true;
                    break;
                case TipAct.Hide:
                    Armed = false;
                    Shown = 0;
                    break;
            }
        }

        /// <summary>The hover time went by: the timer, where it is armed.</summary>
        public void Rest()
        {
            if (!Armed)
            {
                return;
            }
            Armed = false;
            if (rules.Rested(on))
            {
                Shown = on!.Value;
            }
        }

        public void Press()
        {
            Armed = false;
            rules.Pressed();
            Shown = 0;
        }

        public void Leave()
        {
            Armed = false;
            Shown = 0;
            rules.Left();
        }
    }

    /// <summary>Red first: the tip showed as the pointer came onto the button.</summary>
    [Fact]
    public void TheTipComesOnceThePointerHasRested()
    {
        var bar = new Bar();
        bar.Point(1);
        Assert.Equal((0, true), (bar.Shown, bar.Armed));
        bar.Rest();
        Assert.Equal((1, false), (bar.Shown, bar.Armed));
    }

    /// <summary>A pointer crossing the bar shows nothing: each button's wait ends as it goes on to the next.</summary>
    [Fact]
    public void APointerCrossingTheBarShowsNothing()
    {
        var bar = new Bar();
        bar.Point(1);
        bar.Point(2);
        bar.Point(null);
        Assert.Equal((0, false), (bar.Shown, bar.Armed));
        bar.Rest();
        Assert.Equal(0, bar.Shown);

        // The wait is for the button the pointer is on when it ends: the one before has none.
        bar.Point(1);
        bar.Point(2);
        bar.Rest();
        Assert.Equal(2, bar.Shown);
    }

    /// <summary>The bar laid out again under a still pointer (a window renamed) asks again: the wait runs on, not from its start.</summary>
    [Fact]
    public void AskedAgainForTheSameButtonTheWaitRunsOn()
    {
        var rules = new TipRest<int>();
        Assert.Equal(TipAct.Wait, rules.Over(1, shown: false, now: 0));
        Assert.Equal(TipAct.None, rules.Over(1, shown: false, now: 200));
        Assert.True(rules.Rested(1));
        // Up, it is drawn again where it stands, its words as they are now.
        Assert.Equal(TipAct.Show, rules.Over(1, shown: true, now: 600));
    }

    /// <summary>With one up, the next button's comes at once, as Windows moves a tooltip along its taskbar; and across a gap between two buttons.</summary>
    [Fact]
    public void FromOneButtonToTheNextTheTipMovesAtOnce()
    {
        var bar = new Bar();
        bar.Point(1);
        bar.Rest();
        bar.Point(2);
        Assert.Equal((2, false), (bar.Shown, bar.Armed));

        // The gap between two buttons, crossed in a moment: gone over it, back at once on the next.
        bar.Now = 1000;
        bar.Point(null);
        Assert.Equal(0, bar.Shown);
        bar.Now = 1000 + TipRest<int>.AgainMs;
        bar.Point(3);
        Assert.Equal(3, bar.Shown);

        // Longer off the buttons, the next one waits again.
        bar.Now = 2000;
        bar.Point(null);
        bar.Now = 2001 + TipRest<int>.AgainMs;
        bar.Point(1);
        Assert.Equal((0, true), (bar.Shown, bar.Armed));
    }

    /// <summary>Red first: the tip stood on through the click, over what the click opened, and came straight back.</summary>
    [Fact]
    public void APressSendsTheTipAwayUntilThePointerHasBeenElsewhere()
    {
        var bar = new Bar();
        bar.Point(1);
        bar.Rest();
        bar.Press();
        Assert.Equal((0, false), (bar.Shown, bar.Armed));
        // The click built the bar again, the pointer still on the button: no tip, no wait.
        bar.Point(1);
        Assert.Equal((0, false), (bar.Shown, bar.Armed));
        bar.Rest();
        Assert.Equal(0, bar.Shown);

        // On another button it waits as ever; back on the first, too.
        bar.Point(2);
        Assert.True(bar.Armed);
        bar.Point(1);
        bar.Rest();
        Assert.Equal(1, bar.Shown);

        // A press during the wait ends it.
        bar.Point(null);
        bar.Now = 5000;
        bar.Point(2);
        bar.Press();
        bar.Rest();
        Assert.Equal(0, bar.Shown);
    }

    /// <summary>Off the bar and back, nothing is held against the button pressed before, and it waits from its start.</summary>
    [Fact]
    public void LeavingTheBarForgetsThePress()
    {
        var bar = new Bar();
        bar.Point(1);
        bar.Rest();
        bar.Press();
        bar.Leave();
        bar.Now = 10_000;
        bar.Point(1);
        Assert.Equal((0, true), (bar.Shown, bar.Armed));
        bar.Rest();
        Assert.Equal(1, bar.Shown);
    }
}
