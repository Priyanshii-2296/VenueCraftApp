using System.Globalization;
using System.Text.RegularExpressions;
using VenueCraftApp.Models;
namespace VenueCraftApp.Services;

/// <summary>Server-side validation mirroring (and extending) the rules in dashboard.js. Never trust the browser.</summary>
public static class EventValidator
{
    private static readonly string[] Rsvp = { "Invited", "Confirmed", "Declined" };
    private static readonly string[] Types = { "Stage", "Table", "Stall", "Seating", "AV Booth" };
    private static readonly Regex Time = new(@"^([01]\d|2[0-3]):[0-5]\d$");
    public static readonly Regex Email = new(@"^[^\s@]+@[^\s@]+\.[^\s@]{2,}$");
    private const decimal MaxMoney = 9_999_999_999m;

    public static List<string> Validate(List<EventDto>? events)
    {
        var err = new List<string>();
        if (events == null || events.Count == 0) { err.Add("At least one event is required."); return err; }
        if (events.Count > 50) err.Add("Too many events (max 50).");
        foreach (var e in events)
        {
            var n = string.IsNullOrWhiteSpace(e.Name) ? "(unnamed)" : e.Name;
            Trim(e);
            if (string.IsNullOrWhiteSpace(e.Name)) e.Name = "Untitled Event";
            if (!Ok(e.Date)) err.Add($"{n}: invalid event date.");
            if (e.Venue.W < 5 || e.Venue.H < 5 || e.Venue.W > 1000 || e.Venue.H > 1000) err.Add($"{n}: venue size must be between 5 and 1000 m.");
            if (e.Budget < 0 || e.Budget > MaxMoney) err.Add($"{n}: invalid total budget.");
            if (e.Items.Any(i => i.E < 0 || i.A < 0 || i.E > MaxMoney || i.A > MaxMoney)) err.Add($"{n}: budget amounts cannot be negative.");
            if (e.Vendors.Any(v => v.Q < 0 || v.Q > MaxMoney)) err.Add($"{n}: vendor quote cannot be negative.");
            if (e.Vendors.Any(v => v.R < 0 || v.R > 5)) err.Add($"{n}: vendor rating must be 0-5.");
            if (e.Vendors.Any(v => !Phone(v.P)) || e.Team.Any(t => !Phone(t.P))) err.Add($"{n}: invalid phone number (10-13 digits).");
            if (e.Guests.Any(g => !Rsvp.Contains(g.S))) err.Add($"{n}: invalid RSVP status.");
            if (e.Tasks.Any(t => !Ok(t.Due))) err.Add($"{n}: invalid task due date.");
            if (e.Timeline.Any(t => t.T != "" && !Time.IsMatch(t.T))) err.Add($"{n}: invalid timeline time.");
            if (e.Layout.Any(l => !Types.Contains(l.T))) err.Add($"{n}: unknown layout item type.");
            if (e.Layout.Any(l => l.K < 0 || l.K > 100000)) err.Add($"{n}: seat count out of range.");
            if (e.Layout.Count > 500 || e.Items.Count > 2000 || e.Guests.Count > 5000 || e.Vendors.Count > 500 || e.Team.Count > 500 || e.Tasks.Count > 1000 || e.Timeline.Count > 500)
                err.Add($"{n}: too many rows.");
            foreach (var l in e.Layout) { l.X = Math.Clamp(l.X, 0, 100); l.Y = Math.Clamp(l.Y, 0, 100); l.S = Math.Clamp(l.S, 0.6, 3); l.R = ((l.R % 360) + 360) % 360; }
        }
        return err;
    }

    private static bool Ok(string? d) => string.IsNullOrEmpty(d) || DateTime.TryParseExact(d, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _);
    private static bool Phone(string? p) { if (string.IsNullOrEmpty(p)) return true; var d = p.Count(char.IsDigit); return d is >= 10 and <= 13; }
    private static string T(string? s, int max) { s = (s ?? "").Trim(); return s.Length > max ? s[..max] : s; }

    private static void Trim(EventDto e)
    {
        e.Name = T(e.Name, 120); e.Sub = T(e.Sub, 200); e.Date ??= "";
        foreach (var i in e.Items) { i.D = T(i.D, 200); i.C = T(i.C, 80); }
        foreach (var v in e.Vendors) { v.N = T(v.N, 120); v.C = T(v.C, 80); v.P = T(v.P, 30); }
        foreach (var t in e.Team) { t.R = T(t.R, 100); t.N = T(t.N, 100); t.P = T(t.P, 30); }
        foreach (var g in e.Guests) g.N = T(g.N, 120);
        foreach (var t in e.Tasks) { t.T = T(t.T, 200); t.Due ??= ""; }
        foreach (var t in e.Timeline) { t.T = T(t.T, 5); t.A = T(t.A, 200); }
        foreach (var l in e.Layout) l.L = T(l.L, 100);
    }
}
