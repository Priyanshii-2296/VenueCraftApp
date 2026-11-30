namespace VenueCraftApp.Data;
public sealed class AuditRepository
{
    private readonly Db _db; private readonly ILogger<AuditRepository> _log;
    public AuditRepository(Db db, ILogger<AuditRepository> log) { _db = db; _log = log; }
    public void Log(int? userId, string action, string detail = "")
    {
        try { _db.Exec("INSERT INTO AuditLog(UserId,Action,Detail) VALUES(@u,@a,@d)", Db.P("@u", userId), Db.P("@a", action), Db.P("@d", detail.Length > 300 ? detail[..300] : detail)); }
        catch (Exception ex) { _log.LogWarning(ex, "Audit log write failed"); }
    }
    public List<object> Recent(int n = 50) => _db.Query(
        $"SELECT TOP ({Math.Clamp(n, 1, 200)}) a.AuditId, ISNULL(u.FullName,'(system)'), a.Action, a.Detail, a.CreatedAt FROM AuditLog a LEFT JOIN Users u ON u.UserId=a.UserId ORDER BY a.AuditId DESC",
        r => (object)new { id = r.GetInt32(0), user = r.GetString(1), action = r.GetString(2), detail = r.GetString(3), at = r.GetDateTime(4) });
}
