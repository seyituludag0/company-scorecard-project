using System.Collections.Concurrent;

namespace Scorecard.Organizations.Identity;

/// <summary>
/// Spec 0002, AC-5: an e-mail that belongs to no account locks after the same 5 failures for the same
/// 15 minutes as a real account, so the lock reveals nothing. In memory: one instance in v1 (plan R-4).
/// </summary>
internal sealed class UnknownAccountLockout(TimeProvider clock)
{
    public const int MaxFailures = 5;

    public static readonly TimeSpan LockDuration = TimeSpan.FromMinutes(15);

    private readonly ConcurrentDictionary<string, Entry> _entries = new(StringComparer.Ordinal);

    public bool IsLocked(string normalizedEmail) =>
        _entries.TryGetValue(normalizedEmail, out var entry)
        && entry.LockedUntil is { } until
        && until > clock.GetUtcNow();

    public void RecordFailure(string normalizedEmail)
    {
        var now = clock.GetUtcNow();
        _entries.AddOrUpdate(
            normalizedEmail,
            _ => new Entry(1, null),
            (_, entry) =>
            {
                if (entry.LockedUntil is { } lockedUntil && lockedUntil > now)
                {
                    return entry; // failures while locked neither extend nor lift the lock
                }

                var failures = entry.LockedUntil is null ? entry.Failures + 1 : 1;
                return failures >= MaxFailures ? new Entry(0, now + LockDuration) : new Entry(failures, null);
            });
    }

    private sealed record Entry(int Failures, DateTimeOffset? LockedUntil);
}
