using Microsoft.EntityFrameworkCore;
using playground_anon.Data;
using playground_anon.Models;

namespace playground_anon.Services;

public class UserService
{
    private readonly AppDbContext _db;

    public UserService()
    {
        _db = new AppDbContext();
    }

    public async Task<User> CreateUserAsync(string username, string bio = "")
    {
        var user = new User
        {
            Username = username,
            Bio = bio,
            UniqueLink = GenerateUniqueLink(),
            Avatar = GetDefaultAvatar()
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return user;
    }

    public async Task<User?> GetUserByIdAsync(int id)
    {
        return await _db.Users
            .Include(u => u.ReceivedQuestions)
            .Include(u => u.Answers)
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<User?> GetUserByUsernameAsync(string username)
    {
        return await _db.Users
            .Include(u => u.ReceivedQuestions)
            .Include(u => u.Answers)
            .FirstOrDefaultAsync(u => u.Username == username);
    }

    public async Task<List<User>> GetAllUsersAsync()
    {
        return await _db.Users.ToListAsync();
    }

    public async Task<User?> UpdateUserAsync(int id, string bio, string? avatar = null)
    {
        var user = await GetUserByIdAsync(id);
        if (user != null)
        {
            user.Bio = bio;
            if (!string.IsNullOrEmpty(avatar))
                user.Avatar = avatar;

            _db.Users.Update(user);
            await _db.SaveChangesAsync();
        }
        return user;
    }

    public async Task<bool> FollowUserAsync(int followerId, int followingId)
    {
        if (followerId == followingId) return false;

        var existing = await _db.Follows
            .FirstOrDefaultAsync(f => f.FollowerId == followerId && f.FollowingId == followingId);

        if (existing != null) return false;

        var follow = new Follow
        {
            FollowerId = followerId,
            FollowingId = followingId
        };

        _db.Follows.Add(follow);
        var user = await GetUserByIdAsync(followingId);
        if (user != null)
        {
            user.FollowersCount++;
            _db.Users.Update(user);
        }

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UnfollowUserAsync(int followerId, int followingId)
    {
        var follow = await _db.Follows
            .FirstOrDefaultAsync(f => f.FollowerId == followerId && f.FollowingId == followingId);

        if (follow == null) return false;

        _db.Follows.Remove(follow);
        var user = await GetUserByIdAsync(followingId);
        if (user != null)
        {
            user.FollowersCount = Math.Max(0, user.FollowersCount - 1);
            _db.Users.Update(user);
        }

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> IsFollowingAsync(int followerId, int followingId)
    {
        return await _db.Follows
            .AnyAsync(f => f.FollowerId == followerId && f.FollowingId == followingId);
    }

    private string GenerateUniqueLink()
    {
        return $"ask/{Guid.NewGuid().ToString().Substring(0, 8)}";
    }

    private string GetDefaultAvatar()
    {
        var colors = new[] { "FF6B6B", "4ECDC4", "45B7D1", "FFA07A", "98D8C8", "F7DC6F" };
        var random = new Random();
        return colors[random.Next(colors.Length)];
    }
}
