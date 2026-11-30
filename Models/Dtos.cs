using System.Text.Json.Serialization;
namespace VenueCraftApp.Models;

// Property names match the JSON shape the existing dashboard.js already uses.
public class VenueDto { [JsonPropertyName("w")] public decimal W { get; set; } = 30; [JsonPropertyName("h")] public decimal H { get; set; } = 20; }
public class BudgetItemDto { [JsonPropertyName("d")] public string D { get; set; } = ""; [JsonPropertyName("c")] public string C { get; set; } = ""; [JsonPropertyName("e")] public decimal E { get; set; } [JsonPropertyName("a")] public decimal A { get; set; } }
public class TeamDto { [JsonPropertyName("r")] public string R { get; set; } = ""; [JsonPropertyName("n")] public string N { get; set; } = ""; [JsonPropertyName("p")] public string P { get; set; } = ""; }
public class LayoutDto
{
    [JsonPropertyName("t")] public string T { get; set; } = "";
    [JsonPropertyName("x")] public double X { get; set; }
    [JsonPropertyName("y")] public double Y { get; set; }
    [JsonPropertyName("l")] public string L { get; set; } = "";
    [JsonPropertyName("k")] public int K { get; set; }
    [JsonPropertyName("s")] public double S { get; set; } = 1;
    [JsonPropertyName("r")] public int R { get; set; }
}
public class GuestDto { [JsonPropertyName("n")] public string N { get; set; } = ""; [JsonPropertyName("s")] public string S { get; set; } = "Invited"; }
public class TaskDto { [JsonPropertyName("t")] public string T { get; set; } = ""; [JsonPropertyName("due")] public string Due { get; set; } = ""; [JsonPropertyName("done")] public bool Done { get; set; } }
public class VendorDto
{
    [JsonPropertyName("n")] public string N { get; set; } = ""; [JsonPropertyName("c")] public string C { get; set; } = "";
    [JsonPropertyName("p")] public string P { get; set; } = ""; [JsonPropertyName("q")] public decimal Q { get; set; } [JsonPropertyName("r")] public int R { get; set; }
}
public class TimelineDto { [JsonPropertyName("t")] public string T { get; set; } = ""; [JsonPropertyName("a")] public string A { get; set; } = ""; }

public class EventDto
{
    [JsonPropertyName("id")] public long Id { get; set; }
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("sub")] public string Sub { get; set; } = "";
    [JsonPropertyName("date")] public string Date { get; set; } = "";
    [JsonPropertyName("venue")] public VenueDto Venue { get; set; } = new();
    [JsonPropertyName("budget")] public decimal Budget { get; set; }
    [JsonPropertyName("items")] public List<BudgetItemDto> Items { get; set; } = new();
    [JsonPropertyName("team")] public List<TeamDto> Team { get; set; } = new();
    [JsonPropertyName("layout")] public List<LayoutDto> Layout { get; set; } = new();
    [JsonPropertyName("guests")] public List<GuestDto> Guests { get; set; } = new();
    [JsonPropertyName("tasks")] public List<TaskDto> Tasks { get; set; } = new();
    [JsonPropertyName("vendors")] public List<VendorDto> Vendors { get; set; } = new();
    [JsonPropertyName("timeline")] public List<TimelineDto> Timeline { get; set; } = new();
    [JsonPropertyName("owner")] public string? Owner { get; set; }   // filled for Viewer/Admin listings
}

public class StateDto { [JsonPropertyName("events")] public List<EventDto> Events { get; set; } = new(); }
public record RegisterRequest(string? FullName, string? Email, string? Password);
public record LoginRequest(string? Email, string? Password);
public record RoleRequest(string? Role);
