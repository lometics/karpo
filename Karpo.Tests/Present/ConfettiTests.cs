// §801: the confetti of a copy that just became Pro (Karpo.Core\\Confetti.cs): one burst from the panel's two lower corners, seen
// only between its throw and its end, never past the panel's sides.

using Karpo.Core;

namespace Karpo.Tests.Present;

public sealed class ConfettiTests
{
    [Fact]
    public void ABurstIsThrownFromBothLowerCorners()
    {
        var burst = Confetti.Burst(23, 400, 600);

        Assert.Equal(Confetti.Count, burst.Count);
        Assert.Equal(burst, Confetti.Burst(23, 400, 600));
        Assert.Equal(Confetti.Count / 2, burst.Count(piece => piece.X == 0 && piece.Reach > 0));
        Assert.Equal(Confetti.Count / 2, burst.Count(piece => piece.X == 400 && piece.Reach < 0));
        Assert.All(burst, piece => Assert.True(piece.Y > 600));
        Assert.Equal(Confetti.Colours.Count, burst.Select(piece => piece.Hue).Distinct().Count());
        Assert.All(burst, piece => Assert.InRange(piece.Hue, 0, Confetti.Colours.Count - 1));
    }

    [Theory]
    [InlineData(0, 600)]
    [InlineData(400, 0)]
    [InlineData(double.NaN, 600)]
    [InlineData(400, double.PositiveInfinity)]
    public void NoPanelHasNoBurst(double width, double height) => Assert.Empty(Confetti.Burst(23, width, height));

    [Fact]
    public void APieceIsSeenFromItsThrowToTheBurstsEnd()
    {
        foreach (var piece in Confetti.Burst(5, 400, 600))
        {
            Assert.Equal(0, Confetti.At(piece, piece.DelayMs - 0.01).Opacity);
            Assert.Equal(1, Confetti.At(piece, piece.DelayMs + 100).Opacity);
            Assert.Equal(0, Confetti.At(piece, Confetti.DurationMs).Opacity, 6);
            Assert.True(Confetti.At(piece, 700).Y < 600, "a piece never came into sight");
            for (var ms = 0d; ms <= Confetti.DurationMs; ms += 50)
            {
                var pose = Confetti.At(piece, ms);
                Assert.InRange(pose.X, 0, 400);
                Assert.InRange(pose.Seen, 0.12, 1);
                Assert.InRange(pose.Opacity, 0, 1);
            }
        }
    }
}
