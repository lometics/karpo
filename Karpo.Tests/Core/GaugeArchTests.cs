using Karpo.Core;
using Xunit;

namespace Karpo.Tests.Core;

/// <summary>§726: a gauge's arch.</summary>
public sealed class GaugeArchTests
{
    private static float Long(IReadOnlyList<(float X, float Y)> way) =>
        way.Zip(way.Skip(1), (a, b) => MathF.Sqrt(((b.X - a.X) * (b.X - a.X)) + ((b.Y - a.Y) * (b.Y - a.Y)))).Sum();

    [Fact]
    public void ItRunsFromTheLeftFootToTheRightInsideItsBox()
    {
        var way = GaugeArch.Line(240, 64, 13, 24, 1);
        Assert.Equal((6.5f, 57.5f), way[0]);
        Assert.Equal(233.5f, way[^1].X, 2);
        Assert.Equal(57.5f, way[^1].Y, 2);
        Assert.All(way, point => Assert.True(point is { X: >= 6.49f and <= 233.51f, Y: >= 6.49f and <= 57.51f }));
    }

    [Theory]
    [InlineData(0.05)]
    [InlineData(0.5)]
    [InlineData(0.8)]
    public void AShareIsThatMuchOfItsLength(double share) =>
        Assert.Equal(share, Long(GaugeArch.Line(240, 64, 13, 24, share)) / Long(GaugeArch.Line(240, 64, 13, 24, 1)), 3);

    [Fact]
    public void NothingUsedNoRoomAndTooMuchAreAllDrawnSafely()
    {
        Assert.Empty(GaugeArch.Line(240, 64, 13, 24, 0));
        Assert.Empty(GaugeArch.Line(10, 64, 13, 24, 1));
        Assert.Equal(Long(GaugeArch.Line(240, 64, 13, 24, 1)), Long(GaugeArch.Line(240, 64, 13, 24, 1.4)), 2);
        // A box too narrow for its corners: they are as round as it allows.
        Assert.NotEmpty(GaugeArch.Line(30, 64, 13, 24, 1));
    }
}
