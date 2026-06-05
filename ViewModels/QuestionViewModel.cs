using System.Collections.ObjectModel;
using playground_anon.Models;
using playground_anon.Services;

namespace playground_anon.ViewModels;

public class QuestionViewModel : BaseViewModel
{
    private readonly QuestionService _questionService;
    private readonly UserService _userService;
    private ObservableCollection<Question> _unansweredQuestions;
    private ObservableCollection<Question> _answeredQuestions;
    private ObservableCollection<Answer> _userAnswers;
    private Question _selectedQuestion;
    private int _currentUserId;

    public ObservableCollection<Question> UnansweredQuestions
    {
        get => _unansweredQuestions;
        set => SetProperty(ref _unansweredQuestions, value);
    }

    public ObservableCollection<Question> AnsweredQuestions
    {
        get => _answeredQuestions;
        set => SetProperty(ref _answeredQuestions, value);
    }

    public ObservableCollection<Answer> UserAnswers
    {
        get => _userAnswers;
        set => SetProperty(ref _userAnswers, value);
    }

    public Question SelectedQuestion
    {
        get => _selectedQuestion;
        set => SetProperty(ref _selectedQuestion, value);
    }

    public QuestionViewModel()
    {
        _questionService = new QuestionService();
        _userService = new UserService();
        UnansweredQuestions = new ObservableCollection<Question>();
        AnsweredQuestions = new ObservableCollection<Question>();
        UserAnswers = new ObservableCollection<Answer>();
    }

    public async Task LoadQuestionsAsync(int userId)
    {
        try
        {
            IsLoading = true;
            _currentUserId = userId;

            var unanswered = await _questionService.GetUnansweredQuestionsAsync(userId);
            UnansweredQuestions.Clear();
            foreach (var q in unanswered)
            {
                UnansweredQuestions.Add(q);
            }

            var answered = await _questionService.GetAnsweredQuestionsAsync(userId);
            AnsweredQuestions.Clear();
            foreach (var q in answered)
            {
                AnsweredQuestions.Add(q);
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error loading questions: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    public async Task LoadUserAnswersAsync(int userId)
    {
        try
        {
            IsLoading = true;
            var answers = await _questionService.GetUserAnswersAsync(userId);
            UserAnswers.Clear();
            foreach (var answer in answers)
            {
                UserAnswers.Add(answer);
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error loading answers: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    public async Task SendQuestionAsync(int recipientId, string text, bool isAnonymous, int? askerId = null)
    {
        try
        {
            IsLoading = true;
            await _questionService.CreateQuestionAsync(recipientId, text, askerId, isAnonymous);
            ErrorMessage = string.Empty;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error sending question: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    public async Task AnswerQuestionAsync(int questionId, string answerText)
    {
        try
        {
            IsLoading = true;
            await _questionService.AnswerQuestionAsync(questionId, _currentUserId, answerText);
            await LoadQuestionsAsync(_currentUserId);
            ErrorMessage = string.Empty;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error answering question: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    public async Task LikeAnswerAsync(int answerId)
    {
        try
        {
            var liked = await _questionService.LikeAnswerAsync(_currentUserId, answerId);
            if (liked)
            {
                await LoadUserAnswersAsync(_currentUserId);
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error liking answer: {ex.Message}";
        }
    }

    public async Task UnlikeAnswerAsync(int answerId)
    {
        try
        {
            await _questionService.UnlikeAnswerAsync(_currentUserId, answerId);
            await LoadUserAnswersAsync(_currentUserId);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error unliking answer: {ex.Message}";
        }
    }
}
