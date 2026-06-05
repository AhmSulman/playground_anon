namespace playground_anon.Models;

public class Question
{
    public int Id { get; set; }
    public string Text { get; set; }
    public int? AskerUserId { get; set; }
    public int RecipientUserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsAnonymous { get; set; } = true;
    public bool IsAnswered { get; set; }

    public virtual User AskerUser { get; set; }
    public virtual User RecipientUser { get; set; }
    public virtual Answer Answer { get; set; }
}
