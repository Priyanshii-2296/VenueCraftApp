using System.Collections.Concurrent;
namespace VenueCraftApp.Services;

/// <summary>Very small in-memory brute-force guard: 5 failed logins per email locks it for 5 minutes.</summary>
public sealed class LoginThrottle
{
    private readonly ConcurrentDictionary<string, (int Fails, DateTime LockedUntil)> _s = new();
    public bool IsLocked(string email) => _s.TryGetValue(email, out var v) && v.LockedUntil > DateTime.UtcNow;
    public void Fail(string email) => _s.AddOrUpdate(email, _ => (1, DateTime.MinValue), (_, v) =>
        v.Fails + 1 >= 5 ? (0, DateTime.UtcNow.AddMinutes(5)) : (v.Fails + 1, v.LockedUntil));
    public void Reset(string email) => _s.TryRemove(email, out _);
}
