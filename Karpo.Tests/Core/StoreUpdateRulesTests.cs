using Karpo.Core;
using Xunit;

namespace Karpo.Tests.Core;

/// <summary>§725: when a downloaded update may close Karpo.</summary>
public sealed class StoreUpdateRulesTests
{
    private static readonly UpdateMoment Quiet = new(TimeSpan.FromHours(3), false, false, false, TimeSpan.FromMinutes(10));

    [Fact]
    public void ItGoesInWhileNobodyIsAtThePc()
    {
        Assert.True(StoreUpdateRules.MayInstall(Quiet));
        Assert.True(StoreUpdateRules.MayInstall(Quiet with { Locked = true, Idle = TimeSpan.Zero }));
        Assert.True(StoreUpdateRules.MayInstall(Quiet with { Locked = true, FullScreen = true }));
    }

    [Fact]
    public void NeverOverSomebodysWorkNorBeforeWindowsWouldStartItAgain()
    {
        Assert.False(StoreUpdateRules.MayInstall(Quiet with { Idle = TimeSpan.FromMinutes(4) }));
        Assert.False(StoreUpdateRules.MayInstall(Quiet with { FullScreen = true }));
        Assert.False(StoreUpdateRules.MayInstall(Quiet with { Editing = true }));
        Assert.False(StoreUpdateRules.MayInstall(Quiet with { Running = TimeSpan.FromSeconds(60), Locked = true }));
        Assert.True(StoreUpdateRules.FirstLook > StoreUpdateRules.RanEnough);
    }
}
