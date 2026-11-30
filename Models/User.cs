namespace VenueCraftApp.Models;
public static class Roles
{
    public const string Administrator = "Administrator", Participant = "Participant", Viewer = "Viewer";
    public static readonly string[] All = { Administrator, Participant, Viewer };
}
public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = Roles.Participant;
    public DateTime CreatedAt { get; set; }
}
