using playground_anon.Services;
using playground_anon.ViewModels;

namespace playground_anon.Pages;

public partial class ProfilePage : ContentPage
{
    private readonly HomeViewModel _homeViewModel;
    private readonly QuestionViewModel _questionViewModel;
    private readonly UserService _userService;

    public ProfilePage()
    {
        InitializeComponent();
        _homeViewModel = new HomeViewModel();
        _questionViewModel = new QuestionViewModel();
        _userService = new UserService();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadUsers();
    }

    private async Task LoadUsers()
    {
        var users = await _userService.GetAllUsersAsync();
        ProfilePicker.ItemsSource = users;
        ProfilePicker.ItemDisplayBinding = new Binding("Username");
        ProfilePicker.SelectedIndexChanged += OnProfileSelected;
    }

    private async void OnProfileSelected(object sender, EventArgs e)
    {
        if (ProfilePicker.SelectedItem is Models.User user && user.Id > 0)
        {
            int userId = user.Id;
            await _homeViewModel.LoadCurrentUserAsync(userId);
            await _questionViewModel.LoadUserAnswersAsync(userId);
            BindingContext = new { _homeViewModel.CurrentUser, _questionViewModel.UserAnswers };
        }
    }

    public async void OnUpdateProfileClicked(object sender, EventArgs e)
    {
        if (sender is not Button button) return;

        var parent = (button.Parent as VerticalStackLayout)?.Parent as VerticalStackLayout;
        if (parent == null) return;

        var bioEditor = parent.FindByName<Editor>("BioEditEntry");
        if (bioEditor == null) return;

        var bio = bioEditor.Text;
        if (_homeViewModel.CurrentUser != null)
        {
            await _homeViewModel.UpdateProfileAsync(bio, null);
            await DisplayAlert("Success", "Profile updated!", "OK");
            bioEditor.Text = string.Empty;
        }
    }
}
