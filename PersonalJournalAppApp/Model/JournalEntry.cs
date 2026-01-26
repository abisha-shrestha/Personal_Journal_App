namespace PersonalJournalAppApp.Models;

public class JournalEntry
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
