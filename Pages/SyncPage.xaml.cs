using playground_anon.Services;

namespace playground_anon.Pages;

public partial class SyncPage : ContentPage
{
    private readonly DataSyncService _syncService;

    public SyncPage()
    {
        InitializeComponent();
        _syncService = new DataSyncService();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadBackups();
    }

    private void LoadBackups()
    {
        var backups = _syncService.GetAvailableBackups();
        BackupsCollectionView.ItemsSource = backups;
        NoBackupsLabel.IsVisible = backups.Count == 0;
    }

    public async void OnExportClicked(object sender, EventArgs e)
    {
        try
        {
            var filePath = await _syncService.ExportDataAsync();
            if (!string.IsNullOrEmpty(filePath))
            {
                await DisplayAlert("Success", $"Data exported to:\n{Path.GetFileName(filePath)}", "OK");
                LoadBackups();
            }
            else
            {
                await DisplayAlert("Error", "Failed to export data", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Export failed: {ex.Message}", "OK");
        }
    }

    public async void OnImportClicked(object sender, EventArgs e)
    {
        try
        {
            var jsonType = new FilePickerFileType(
                new Dictionary<DevicePlatform, IEnumerable<string>>
                {
                    { DevicePlatform.WinUI, new[] { ".json" } },
                    { DevicePlatform.Android, new[] { "application/json" } }
                });

            var result = await FilePicker.Default.PickAsync(new PickOptions
            {
                FileTypes = jsonType,
                PickerTitle = "Select backup file"
            });

            if (result == null) return;

            var success = await _syncService.ImportDataAsync(result.FullPath);
            if (success)
            {
                await DisplayAlert("Success", "Data imported successfully!", "OK");
                LoadBackups();
            }
            else
            {
                await DisplayAlert("Error", "Failed to import data", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Import failed: {ex.Message}", "OK");
        }
    }

    public async void OnRestoreClicked(object sender, EventArgs e)
    {
        if (sender is not Button button) return;
        if (button.BindingContext is not string filePath) return;

        var confirmed = await DisplayAlert("Confirm", "This will overwrite existing data. Continue?", "Yes", "No");
        if (confirmed)
        {
            var success = await _syncService.ImportDataAsync(filePath);
            if (success)
            {
                await DisplayAlert("Success", "Data restored!", "OK");
            }
            else
            {
                await DisplayAlert("Error", "Failed to restore", "OK");
            }
        }
    }

    public async void OnDeleteBackupClicked(object sender, EventArgs e)
    {
        if (sender is not Button button) return;
        if (button.BindingContext is not string filePath) return;

        var confirmed = await DisplayAlert("Confirm", "Delete this backup?", "Yes", "No");
        if (confirmed)
        {
            var success = await _syncService.DeleteBackupAsync(filePath);
            if (success)
            {
                await DisplayAlert("Success", "Backup deleted", "OK");
                LoadBackups();
            }
        }
    }
}
