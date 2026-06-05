using playground_anon.ViewModels;

namespace playground_anon.Pages;

public partial class HomePage : ContentPage
{
    private readonly HomeViewModel _viewModel;

    public HomePage()
    {
        InitializeComponent();
        _viewModel = new HomeViewModel();
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadAllUsersAsync();
    }

    public async void OnCreateUserClicked(object sender, EventArgs e)
    {
        if (sender is not Button button) return;

        var parent = button.Parent as VerticalStackLayout;
        if (parent == null) return;

        var usernameEntry = parent.FindByName<Entry>("UsernameEntry");
        var bioEditor = parent.FindByName<Editor>("BioEntry");

        if (usernameEntry == null || bioEditor == null) return;

        var username = usernameEntry.Text;
        var bio = bioEditor.Text;

        if (string.IsNullOrWhiteSpace(username))
        {
            await DisplayAlert("Error", "Username is required", "OK");
            return;
        }

        await _viewModel.CreateUserAsync(username, bio ?? "");
        usernameEntry.Text = string.Empty;
        bioEditor.Text = string.Empty;

        if (_viewModel.CurrentUser != null)
        {
            await DisplayAlert("Success", $"Profile created for {username}", "OK");
            await _viewModel.LoadAllUsersAsync();
        }
    }
}
