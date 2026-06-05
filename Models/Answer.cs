namespace playground_anon.Models;

public class Answer
{
    public int Id { get; set; }
    public int QuestionId { get; set; }
    public int UserId { get; set; }
    public string Text { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int LikesCount { get; set; }

    public virtual Question Question { get; set; }
    public virtual User User { get; set; }
    public virtual ICollection<Like> Likes { get; set; } = new List<Like>();
}
