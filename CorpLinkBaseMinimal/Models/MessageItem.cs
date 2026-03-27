namespace CorpLinkBaseMinimal.Models;

public class MessageItem
{
    public Guid Id { get; set; }
    public string Author { get; set; } = "Вы";
    public string Text { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
