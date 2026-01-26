using PersonalJournalAppApp.Models;

namespace PersonalJournalAppApp.Services;

public class JournalService
{
    private readonly List<JournalEntry> _entries = new();

    public void AddEntry(string content)
    {
        _entries.Add(new JournalEntry
        {
            Content = content
        });
    }

    public List<JournalEntry> GetEntries() => _entries;
}
