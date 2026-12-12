using System.Collections.Concurrent;

namespace Scorecard.Organizations.Identity;

/// <summary>
/// Spec 0002, AC-5: an e-mail that belongs to no account locks after the same 5 failures for the same
/// 15 minutes as a real account, so the lock reveals nothing. In memory: one instance in v1 (plan R-4).
/// Bounded (review round 1, M-1): an e-mail longer than the column is never recorded, and a full map
/// first drops entries whose lock or last failure is older than the lock duration; still full, a new
/// e-mail is not recorded (the per-IP rate limit still applies).
/// </summary>
internal sealed class UnknownAccountLockout(TimeProvider clock)
{
    public const int MaxFailures = 5;

    public const int MaxEntries = 10_000;

    public static readonly TimeSpan LockDuration = TimeSpan.FromMinutes(15);

    private readonly ConcurrentDictionary<string, Entry> _entries = new(StringComparer.Ordinal);

    internal int Count => _entries.Count;

    public bool IsLocked(string normalizedEmail) =>
        _entries.TryGetValue(normalizedEmail, out var entry)
        && entry.LockedUntil is { } until
        && until > clock.GetUtcNow();

    public void RecordFailure(string normalizedEmail)
    {
        if (normalizedEmail.Length > AppUser.MaxEmailLength)
        {
            return;
        }

        var now = clock.GetUtcNow();
        if (!_entries.ContainsKey(normalizedEmail) && _entries.Count >= MaxEntries)
        {
            Prune(now);
            if (_entries.Count >= MaxEntries)
            {
                return;
            }
        }

        _entries.AddOrUpdate(
            normalizedEmail,
            _ => new Entry(1, null, now),
            (_, entry) =>
            {
                if (entry.LockedUntil is { } lockedUntil && lockedUntil > now)
                {
                    return entry; // failures while locked neither extend nor lift the lock
                }

                var failures = entry.LockedUntil is null ? entry.Failures + 1 : 1;
                return failures >= MaxFailures ? new Entry(0, now + LockDuration, now) : new Entry(failures, null, now);
            });
    }

    private void Prune(DateTimeOffset now)
    {
        foreach (var (email, entry) in _entries)
        {
            var stale = entry.LockedUntil is { } until ? until <= now : entry.LastFailure + LockDuration <= now;
            if (stale)
            {
                _entries.TryRemove(new KeyValuePair<string, Entry>(email, entry));
            }
        }
    }

    private sealed record Entry(int Failures, DateTimeOffset? LockedUntil, DateTimeOffset LastFailure);
}
