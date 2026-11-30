using System.Data.Common;
using VenueCraftApp.Models;
namespace VenueCraftApp.Data;

public sealed class UserRepository
{
    private readonly Db _db;
    public UserRepository(Db db) => _db = db;
    private const string Cols = "UserId, FullName, Email, PasswordHash, Role, CreatedAt";
    private static User Map(DbDataReader r) => new()
    { Id = r.GetInt32(0), FullName = r.GetString(1), Email = r.GetString(2), PasswordHash = r.GetString(3), Role = r.GetString(4), CreatedAt = r.GetDateTime(5) };

    public User? GetById(int id) => _db.Query($"SELECT {Cols} FROM Users WHERE UserId=@id", Map, Db.P("@id", id)).FirstOrDefault();
    public User? GetByEmail(string email) => _db.Query($"SELECT {Cols} FROM Users WHERE Email=@e", Map, Db.P("@e", email)).FirstOrDefault();
    public bool EmailExists(string email) => _db.Scalar<int>("SELECT COUNT(1) FROM Users WHERE Email=@e", Db.P("@e", email)) > 0;
    public int Count() => _db.Scalar<int>("SELECT COUNT(1) FROM Users");
    public int CountAdmins() => _db.Scalar<int>("SELECT COUNT(1) FROM Users WHERE Role='Administrator'");

    public int Create(string fullName, string email, string hash, string role) =>
        _db.Scalar<int>("INSERT INTO Users(FullName,Email,PasswordHash,Role) OUTPUT INSERTED.UserId VALUES(@n,@e,@h,@r)",
            Db.P("@n", fullName), Db.P("@e", email), Db.P("@h", hash), Db.P("@r", role));

    public bool UpdateRole(int id, string role) => _db.Exec("UPDATE Users SET Role=@r WHERE UserId=@id", Db.P("@r", role), Db.P("@id", id)) > 0;
    public bool Delete(int id) => _db.Exec("DELETE FROM Users WHERE UserId=@id", Db.P("@id", id)) > 0;

    public List<object> ListWithCounts() => _db.Query(
        "SELECT u.UserId,u.FullName,u.Email,u.Role,u.CreatedAt,(SELECT COUNT(1) FROM Events e WHERE e.OwnerUserId=u.UserId) FROM Users u ORDER BY u.UserId",
        r => (object)new { id = r.GetInt32(0), fullName = r.GetString(1), email = r.GetString(2), role = r.GetString(3), createdAt = r.GetDateTime(4), events = r.GetInt32(5) });
}
