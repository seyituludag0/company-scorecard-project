using Microsoft.Extensions.Time.Testing;
using Scorecard.Organizations.Identity;

namespace Scorecard.Organizations.Tests;

/// <summary>Spec 0002, AC-5: an unknown e-mail locks exactly like a known account.</summary>
public sealed class UnknownAccountLockoutTests
{
    private readonly FakeTimeProvider _clock = new(new DateTimeOffset(2026, 12, 12, 9, 0, 0, TimeSpan.Zero));

    [Fact]
    public void AC5_four_failures_do_not_lock_the_fifth_does()
    {
        var lockout = new UnknownAccountLockout(_clock);

        for (var i = 0; i < 4; i++)
        {
            lockout.RecordFailure("YOK@BOREAS.COM.TR");
        }

        Assert.False(lockout.IsLocked("YOK@BOREAS.COM.TR"));
        lockout.RecordFailure("YOK@BOREAS.COM.TR");
        Assert.True(lockout.IsLocked("YOK@BOREAS.COM.TR"));
        Assert.False(lockout.IsLocked("BASKA@BOREAS.COM.TR"));
    }

    [Fact]
    public void AC5_lock_ends_after_15_minutes_and_counting_restarts()
    {
        var lockout = new UnknownAccountLockout(_clock);
        for (var i = 0; i < 5; i++)
        {
            lockout.RecordFailure("YOK@BOREAS.COM.TR");
        }

        _clock.Advance(TimeSpan.FromMinutes(15) - TimeSpan.FromSeconds(1));
        Assert.True(lockout.IsLocked("YOK@BOREAS.COM.TR"));

        _clock.Advance(TimeSpan.FromSeconds(1));
        Assert.False(lockout.IsLocked("YOK@BOREAS.COM.TR"));

        lockout.RecordFailure("YOK@BOREAS.COM.TR");
        Assert.False(lockout.IsLocked("YOK@BOREAS.COM.TR"));
    }
}
