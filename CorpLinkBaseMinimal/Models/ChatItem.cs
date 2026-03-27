namespace CorpLinkBaseMinimal.Models;

public class ChatItem
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public List<MessageItem> Messages { get; set; } = new();
}
