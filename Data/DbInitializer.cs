using Microsoft.Data.SqlClient;
using VenueCraftApp.Models;
using VenueCraftApp.Services;
namespace VenueCraftApp.Data;

/// <summary>Creates the database + tables on first run and seeds the demo administrator.</summary>
public sealed class DbInitializer
{
    private readonly Db _db; private readonly UserRepository _users; private readonly EventRepository _events; private readonly ILogger<DbInitializer> _log;
    public DbInitializer(Db db, UserRepository users, EventRepository events, ILogger<DbInitializer> log)
    { _db = db; _users = users; _events = events; _log = log; }

    public void Initialize()
    {
        var sb = new SqlConnectionStringBuilder(_db.ConnectionString);
        var dbName = sb.InitialCatalog;
        if (string.IsNullOrWhiteSpace(dbName)) throw new InvalidOperationException("Connection string must contain Database=<name>.");
        sb.InitialCatalog = "master";
        using (var master = new SqlConnection(sb.ConnectionString))
        {
            master.Open();
            _db.Exec(master, null, "IF DB_ID(@n) IS NULL BEGIN DECLARE @sql NVARCHAR(300)=N'CREATE DATABASE '+QUOTENAME(@n); EXEC(@sql); END", Db.P("@n", dbName));
        }
        var script = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Database", "schema.sql"));
        using (var c = _db.Open())
            foreach (var batch in System.Text.RegularExpressions.Regex.Split(script, @"^\s*GO\s*$", System.Text.RegularExpressions.RegexOptions.Multiline | System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                if (!string.IsNullOrWhiteSpace(batch)) _db.Exec(c, null, batch);
        Seed();
        _log.LogInformation("Database '{Db}' ready.", dbName);
    }

    private void Seed()
    {
        if (_users.Count() > 0) return;
        // Demo administrator (same credentials the original prototype advertised). Change before any real deployment.
        var id = _users.Create("Bansi Bhimani", "bansi@gmail.com", PasswordHasher.Hash("1234"), Roles.Administrator);
        var demo = new EventDto
        {
            Name = "Emulate 2027", Sub = "Marwadi University Fest • Main Campus Grounds",
            Date = DateTime.Today.AddDays(45).ToString("yyyy-MM-dd"), Venue = new() { W = 40, H = 25 }, Budget = 45000,
            Items = { new() { D = "Main Stage Sound System", C = "AV / Tech", E = 15000, A = 14500 }, new() { D = "Food Stall Canopies (x10)", C = "Infrastructure", E = 8000, A = 0 } },
            Team = { new() { R = "Stage Manager", N = "Rahul D.", P = "9876543210" }, new() { R = "Hospitality Lead" } },
            Layout = { new() { T = "Stage", X = 38, Y = 6, L = "Main Stage", K = 0, S = 1.3 }, new() { T = "Table", X = 12, Y = 50, L = "Table 1", K = 8 }, new() { T = "Stall", X = 68, Y = 58, L = "Food Stall" } },
            Guests = { new() { N = "Aarav Shah", S = "Confirmed" }, new() { N = "Meera Patel", S = "Invited" } },
            Tasks = { new() { T = "Book sound vendor", Due = "2026-10-01", Done = true }, new() { T = "Finalize layout", Due = "2026-11-15" } },
            Vendors = { new() { N = "SoundWave AV", C = "AV / Tech", P = "9876500001", Q = 14500, R = 4 }, new() { N = "Shree Caterers", C = "Food", P = "9876500002", Q = 20000, R = 5 } },
            Timeline = { new() { T = "10:00", A = "Registration opens" }, new() { T = "11:00", A = "Inauguration" }, new() { T = "13:00", A = "Lunch break" } }
        };
        _events.SyncOwnerEvents(id, new[] { demo });
    }
}
