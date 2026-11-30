using System.Data.Common;
using System.Globalization;
using VenueCraftApp.Models;
using static VenueCraftApp.Data.Db;
namespace VenueCraftApp.Data;

/// <summary>All event data access. Uses ADO.NET with explicit transactions for multi-table writes.</summary>
public sealed class EventRepository
{
    private readonly Db _db;
    public EventRepository(Db db) => _db = db;

    // ---------- READ ----------
    public List<EventDto> LoadForOwner(int ownerId) => Load(ownerId, null);
    public List<EventDto> LoadAll() => Load(null, null);
    public EventDto? LoadOne(int eventId) => Load(null, eventId).FirstOrDefault();

    private List<EventDto> Load(int? owner, int? eventId)
    {
        using var c = _db.Open();
        var f = (P("@o", owner), P("@id", eventId));
        const string where = "WHERE (@o IS NULL OR e.OwnerUserId=@o) AND (@id IS NULL OR e.EventId=@id)";
        var events = _db.Query(c, null,
            $@"SELECT e.EventId,e.Name,e.Subtitle,e.EventDate,e.VenueWidth,e.VenueLength,e.Budget,u.FullName
               FROM Events e JOIN Users u ON u.UserId=e.OwnerUserId {where} ORDER BY e.EventId",
            r => new EventDto
            {
                Id = r.GetInt32(0), Name = r.GetString(1), Sub = r.GetString(2),
                Date = r.IsDBNull(3) ? "" : r.GetDateTime(3).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                Venue = new VenueDto { W = r.GetDecimal(4), H = r.GetDecimal(5) }, Budget = r.GetDecimal(6), Owner = r.GetString(7)
            }, f.Item1, f.Item2);
        var map = events.ToDictionary(e => e.Id);
        void Child(string table, string cols, Action<EventDto, DbDataReader> add) =>
            _db.Query(c, null, $"SELECT t.EventId,{cols} FROM {table} t JOIN Events e ON e.EventId=t.EventId {where} ORDER BY t.EventId,t.SortOrder",
                r => { if (map.TryGetValue(r.GetInt32(0), out var ev)) add(ev, r); return 0; }, f.Item1, f.Item2);

        Child("BudgetItems", "t.Description,t.Category,t.Estimated,t.Actual", (e, r) => e.Items.Add(new() { D = r.GetString(1), C = r.GetString(2), E = r.GetDecimal(3), A = r.GetDecimal(4) }));
        Child("Vendors", "t.Name,t.Category,t.Phone,t.Quote,t.Rating", (e, r) => e.Vendors.Add(new() { N = r.GetString(1), C = r.GetString(2), P = r.GetString(3), Q = r.GetDecimal(4), R = r.GetByte(5) }));
        Child("TeamRoles", "t.RoleName,t.PersonName,t.Phone", (e, r) => e.Team.Add(new() { R = r.GetString(1), N = r.GetString(2), P = r.GetString(3) }));
        Child("Guests", "t.Name,t.RsvpStatus", (e, r) => e.Guests.Add(new() { N = r.GetString(1), S = r.GetString(2) }));
        Child("Tasks", "t.Title,t.DueDate,t.IsDone", (e, r) => e.Tasks.Add(new() { T = r.GetString(1), Due = r.IsDBNull(2) ? "" : r.GetDateTime(2).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), Done = r.GetBoolean(3) }));
        Child("TimelineItems", "t.TimeSlot,t.Activity", (e, r) => e.Timeline.Add(new() { T = r.GetString(1), A = r.GetString(2) }));
        Child("LayoutItems", "t.ItemType,t.PosX,t.PosY,t.Label,t.Seats,t.Scale,t.Rotation", (e, r) => e.Layout.Add(new() { T = r.GetString(1), X = r.GetDouble(2), Y = r.GetDouble(3), L = r.GetString(4), K = r.GetInt32(5), S = r.GetDouble(6), R = r.GetInt32(7) }));
        return events;
    }

    public int? GetOwnerId(int eventId) => _db.Scalar<int?>("SELECT OwnerUserId FROM Events WHERE EventId=@id", P("@id", eventId));
    public int CountAll() => _db.Scalar<int>("SELECT COUNT(1) FROM Events");

    // ---------- WRITE ----------
    /// <summary>
    /// Makes the owner's events in the database match the submitted list (insert / update / delete) in ONE transaction.
    /// Returns a map of client-side temporary ids -> new database ids.
    /// </summary>
    public Dictionary<long, int> SyncOwnerEvents(int ownerId, IReadOnlyList<EventDto> events)
    {
        using var c = _db.Open();
        using var tx = c.BeginTransaction();
        try
        {
            var existing = new HashSet<int>(_db.Query(c, tx, "SELECT EventId FROM Events WHERE OwnerUserId=@o", r => r.GetInt32(0), P("@o", ownerId)));
            var idMap = new Dictionary<long, int>();
            var keep = new HashSet<int>();
            foreach (var e in events)
            {
                int id;
                var date = ParseDate(e.Date);
                if (e.Id > 0 && e.Id <= int.MaxValue && existing.Contains((int)e.Id))
                {
                    id = (int)e.Id;
                    _db.Exec(c, tx, "UPDATE Events SET Name=@n,Subtitle=@s,EventDate=@d,VenueWidth=@w,VenueLength=@l,Budget=@b WHERE EventId=@id AND OwnerUserId=@o",
                        P("@n", e.Name), P("@s", e.Sub), P("@d", date), P("@w", e.Venue.W), P("@l", e.Venue.H), P("@b", e.Budget), P("@id", id), P("@o", ownerId));
                }
                else
                {
                    id = _db.Scalar<int>(c, tx, "INSERT INTO Events(OwnerUserId,Name,Subtitle,EventDate,VenueWidth,VenueLength,Budget) OUTPUT INSERTED.EventId VALUES(@o,@n,@s,@d,@w,@l,@b)",
                        P("@o", ownerId), P("@n", e.Name), P("@s", e.Sub), P("@d", date), P("@w", e.Venue.W), P("@l", e.Venue.H), P("@b", e.Budget));
                    idMap[e.Id] = id;
                }
                keep.Add(id);
                ReplaceChildren(c, tx, id, e);
            }
            foreach (var gone in existing.Where(x => !keep.Contains(x)))
                _db.Exec(c, tx, "DELETE FROM Events WHERE EventId=@id AND OwnerUserId=@o", P("@id", gone), P("@o", ownerId));
            tx.Commit();
            return idMap;
        }
        catch { tx.Rollback(); throw; }
    }

    private void ReplaceChildren(DbConnection c, DbTransaction tx, int id, EventDto e)
    {
        foreach (var t in new[] { "BudgetItems", "Vendors", "TeamRoles", "Guests", "Tasks", "TimelineItems", "LayoutItems" })
            _db.Exec(c, tx, $"DELETE FROM {t} WHERE EventId=@id", P("@id", id));
        int i = 0;
        foreach (var x in e.Items) _db.Exec(c, tx, "INSERT INTO BudgetItems(EventId,Description,Category,Estimated,Actual,SortOrder) VALUES(@e,@d,@c,@est,@act,@i)", P("@e", id), P("@d", x.D), P("@c", x.C), P("@est", x.E), P("@act", x.A), P("@i", i++));
        i = 0;
        foreach (var x in e.Vendors) _db.Exec(c, tx, "INSERT INTO Vendors(EventId,Name,Category,Phone,Quote,Rating,SortOrder) VALUES(@e,@n,@c,@p,@q,@r,@i)", P("@e", id), P("@n", x.N), P("@c", x.C), P("@p", x.P), P("@q", x.Q), P("@r", (byte)x.R), P("@i", i++));
        i = 0;
        foreach (var x in e.Team) _db.Exec(c, tx, "INSERT INTO TeamRoles(EventId,RoleName,PersonName,Phone,SortOrder) VALUES(@e,@r,@n,@p,@i)", P("@e", id), P("@r", x.R), P("@n", x.N), P("@p", x.P), P("@i", i++));
        i = 0;
        foreach (var x in e.Guests) _db.Exec(c, tx, "INSERT INTO Guests(EventId,Name,RsvpStatus,SortOrder) VALUES(@e,@n,@s,@i)", P("@e", id), P("@n", x.N), P("@s", x.S), P("@i", i++));
        i = 0;
        foreach (var x in e.Tasks) _db.Exec(c, tx, "INSERT INTO Tasks(EventId,Title,DueDate,IsDone,SortOrder) VALUES(@e,@t,@d,@done,@i)", P("@e", id), P("@t", x.T), P("@d", ParseDate(x.Due)), P("@done", x.Done), P("@i", i++));
        i = 0;
        foreach (var x in e.Timeline) _db.Exec(c, tx, "INSERT INTO TimelineItems(EventId,TimeSlot,Activity,SortOrder) VALUES(@e,@t,@a,@i)", P("@e", id), P("@t", x.T), P("@a", x.A), P("@i", i++));
        i = 0;
        foreach (var x in e.Layout) _db.Exec(c, tx, "INSERT INTO LayoutItems(EventId,ItemType,Label,PosX,PosY,Seats,Scale,Rotation,SortOrder) VALUES(@e,@t,@l,@x,@y,@k,@s,@r,@i)", P("@e", id), P("@t", x.T), P("@l", x.L), P("@x", x.X), P("@y", x.Y), P("@k", x.K), P("@s", x.S), P("@r", x.R), P("@i", i++));
    }

    private static DateTime? ParseDate(string? s) =>
        DateTime.TryParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? d : null;

    public static EventDto Blank(string name) => new() { Name = name, Sub = "Add a subtitle", Venue = new VenueDto { W = 30, H = 20 } };
}
