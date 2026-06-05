using System.Collections.ObjectModel;
using playground_anon.Models;
using playground_anon.Services;

namespace playground_anon.ViewModels;

public class HomeViewModel : BaseViewModel
{
    private readonly UserService _userService;
    private readonly QuestionService _questionService;
    private User _currentUser;
    private ObservableCollection<User> _users;

    public User CurrentUser
    {
        get => _currentUser;
        set => SetProperty(ref _currentUser, value);
    }

    public ObservableCollection<User> Users
    {
        get => _users;
        set => SetProperty(ref _users, value);
    }

    public HomeViewModel()
    {
        _userService = new UserService();
        _questionService = new QuestionService();
        Users = new ObservableCollection<User>();
    }

    public async Task LoadCurrentUserAsync(int userId)
    {
        try
        {
            IsLoading = true;
            CurrentUser = await _userService.GetUserByIdAsync(userId);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error loading user: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    public async Task LoadAllUsersAsync()
    {
        try
        {
            IsLoading = true;
            var users = await _userService.GetAllUsersAsync();
            Users.Clear();
            foreach (var user in users)
            {
                Users.Add(user);
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error loading users: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    public async Task CreateUserAsync(string username, string bio)
    {
        try
        {
            IsLoading = true;
            CurrentUser = await _userService.CreateUserAsync(username, bio);
            await LoadAllUsersAsync();
            ErrorMessage = string.Empty;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error creating user: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    public async Task UpdateProfileAsync(string bio, string avatar)
    {
        try
        {
            IsLoading = true;
            if (CurrentUser != null)
            {
                CurrentUser = await _userService.UpdateUserAsync(CurrentUser.Id, bio, avatar);
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error updating profile: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }
}
