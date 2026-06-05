using playground_anon.Services;
using playground_anon.ViewModels;

namespace playground_anon.Pages;

public partial class QuestionsPage : ContentPage
{
    private readonly QuestionViewModel _viewModel;
    private readonly UserService _userService;
    private int _selectedUserId;

    public QuestionsPage()
    {
        InitializeComponent();
        _viewModel = new QuestionViewModel();
        _userService = new UserService();
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadUsers();
    }

    private async Task LoadUsers()
    {
        var users = await _userService.GetAllUsersAsync();
        UserPicker.ItemsSource = users;
        UserPicker.ItemDisplayBinding = new Binding("Username");
        UserPicker.SelectedIndexChanged += OnUserSelected;
    }

    private async void OnUserSelected(object sender, EventArgs e)
    {
        if (UserPicker.SelectedItem is Models.User user && user.Id > 0)
        {
            _selectedUserId = user.Id;
            await _viewModel.LoadQuestionsAsync(_selectedUserId);
        }
    }

    public async void OnAnswerClicked(object sender, EventArgs e)
    {
        if (sender is not Button button) return;

        var parent = button.Parent as VerticalStackLayout;
        if (parent == null) return;

        var answerEditor = parent.FindByName<Editor>("AnswerEntry");
        if (answerEditor == null || _viewModel.UnansweredQuestions.Count == 0) return;

        if (string.IsNullOrWhiteSpace(answerEditor.Text))
        {
            await DisplayAlert("Error", "Please enter an answer", "OK");
            return;
        }

        // Get the current question from the binding context
        var question = parent.BindingContext as playground_anon.Models.Question;
        if (question == null) return;

        await _viewModel.AnswerQuestionAsync(question.Id, answerEditor.Text);
        answerEditor.Text = string.Empty;
        await DisplayAlert("Success", "Answer posted!", "OK");
    }
}
