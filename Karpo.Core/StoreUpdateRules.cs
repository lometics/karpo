// §725: when an update of the Store's goes into a Karpo that runs all day (docs\widgets.md §725). The Store's side and the
// moment's facts are the dock's (Karpo.Dock\Dock.Updates.cs); Themia has the same rules.

namespace Karpo.Core;

/// <summary>§725: what goes on when a downloaded update waits: how long Karpo ran, whether it is being edited, an app is in full screen, the session is locked, and the time since the last input.</summary>
public readonly record struct UpdateMoment(TimeSpan Running, bool Editing, bool FullScreen, bool Locked, TimeSpan Idle);

/// <summary>§725: the rules of an update that closes Karpo for some seconds. Pure.</summary>
public static class StoreUpdateRules
{
    /// <summary>What Windows starts the new version with.</summary>
    public const string Switch = "--updated";

    /// <summary>The first question, past the start's own work.</summary>
    public static readonly TimeSpan FirstLook = TimeSpan.FromMinutes(5);

    /// <summary>Between two questions.</summary>
    public static readonly TimeSpan LookAgain = TimeSpan.FromHours(6);

    /// <summary>How often a waiting update looks for its moment.</summary>
    public static readonly TimeSpan MomentAgain = TimeSpan.FromMinutes(1);

    /// <summary>Windows starts only an app again that ran for 60 seconds; the rest is margin.</summary>
    public static readonly TimeSpan RanEnough = TimeSpan.FromSeconds(90);

    /// <summary>No key and no mouse for this long: nobody is at the PC.</summary>
    public static readonly TimeSpan IdleEnough = TimeSpan.FromMinutes(5);

    /// <summary>Whether the update may go in now.</summary>
    public static bool MayInstall(UpdateMoment now) =>
        now.Running >= RanEnough && !now.Editing && (now.Locked || (!now.FullScreen && now.Idle >= IdleEnough));
}
