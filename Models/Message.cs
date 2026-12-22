namespace Wayora.Models;

/// <summary>A message sent from the contact form (table: Messages). Only what is needed is stored.</summary>
public class Message
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Body { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}
