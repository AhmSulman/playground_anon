namespace playground_anon.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; }
    public string Bio { get; set; }
    public string Avatar { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int FollowersCount { get; set; }
    public int QuestionsCount { get; set; }
    public string UniqueLink { get; set; }

    public virtual ICollection<Question> ReceivedQuestions { get; set; } = new List<Question>();
    public virtual ICollection<Answer> Answers { get; set; } = new List<Answer>();
    public virtual ICollection<Like> Likes { get; set; } = new List<Like>();
    public virtual ICollection<Follow> Following { get; set; } = new List<Follow>();
}
