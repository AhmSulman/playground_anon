using Microsoft.EntityFrameworkCore;
using playground_anon.Data;
using playground_anon.Models;

namespace playground_anon.Services;

public class QuestionService
{
    private readonly AppDbContext _db;

    public QuestionService()
    {
        _db = new AppDbContext();
    }

    public async Task<Question> CreateQuestionAsync(int recipientUserId, string text, int? askerUserId = null, bool isAnonymous = true)
    {
        var question = new Question
        {
            Text = text,
            RecipientUserId = recipientUserId,
            AskerUserId = askerUserId,
            IsAnonymous = isAnonymous
        };

        _db.Questions.Add(question);

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == recipientUserId);
        if (user != null)
        {
            user.QuestionsCount++;
            _db.Users.Update(user);
        }

        await _db.SaveChangesAsync();
        return question;
    }

    public async Task<List<Question>> GetUnansweredQuestionsAsync(int userId)
    {
        return await _db.Questions
            .Where(q => q.RecipientUserId == userId && !q.IsAnswered)
            .Include(q => q.AskerUser)
            .OrderByDescending(q => q.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<Question>> GetAnsweredQuestionsAsync(int userId)
    {
        return await _db.Questions
            .Where(q => q.RecipientUserId == userId && q.IsAnswered)
            .Include(q => q.Answer)
            .Include(q => q.AskerUser)
            .OrderByDescending(q => q.CreatedAt)
            .ToListAsync();
    }

    public async Task<Question?> GetQuestionByIdAsync(int id)
    {
        return await _db.Questions
            .Include(q => q.AskerUser)
            .Include(q => q.RecipientUser)
            .Include(q => q.Answer)
            .FirstOrDefaultAsync(q => q.Id == id);
    }

    public async Task<Answer?> AnswerQuestionAsync(int questionId, int userId, string answerText)
    {
        var question = await GetQuestionByIdAsync(questionId);
        if (question == null || question.IsAnswered) return null;

        var answer = new Answer
        {
            QuestionId = questionId,
            UserId = userId,
            Text = answerText
        };

        _db.Answers.Add(answer);
        question.IsAnswered = true;
        _db.Questions.Update(question);

        await _db.SaveChangesAsync();
        return answer;
    }

    public async Task<Answer?> GetAnswerByIdAsync(int id)
    {
        return await _db.Answers
            .Include(a => a.User)
            .Include(a => a.Question)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<bool> LikeAnswerAsync(int userId, int answerId)
    {
        var existing = await _db.Likes
            .FirstOrDefaultAsync(l => l.UserId == userId && l.AnswerId == answerId);

        if (existing != null) return false;

        var like = new Like
        {
            UserId = userId,
            AnswerId = answerId
        };

        _db.Likes.Add(like);

        var answer = await GetAnswerByIdAsync(answerId);
        if (answer != null)
        {
            answer.LikesCount++;
            _db.Answers.Update(answer);
        }

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UnlikeAnswerAsync(int userId, int answerId)
    {
        var like = await _db.Likes
            .FirstOrDefaultAsync(l => l.UserId == userId && l.AnswerId == answerId);

        if (like == null) return false;

        _db.Likes.Remove(like);

        var answer = await GetAnswerByIdAsync(answerId);
        if (answer != null)
        {
            answer.LikesCount = Math.Max(0, answer.LikesCount - 1);
            _db.Answers.Update(answer);
        }

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> HasLikedAnswerAsync(int userId, int answerId)
    {
        return await _db.Likes
            .AnyAsync(l => l.UserId == userId && l.AnswerId == answerId);
    }

    public async Task<List<Answer>> GetUserAnswersAsync(int userId)
    {
        return await _db.Answers
            .Where(a => a.UserId == userId)
            .Include(a => a.Question)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();
    }
}
