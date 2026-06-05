namespace playground_anon.Models;

public class Like
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int AnswerId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public virtual User User { get; set; }
    public virtual Answer Answer { get; set; }
}
