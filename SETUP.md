# Setup Guide - Playground Anon

## Prerequisites Installation

### Windows Setup

1. **Install .NET 10.0 SDK**
   - Download from: https://dotnet.microsoft.com/download
   - Version: .NET 10.0 or later
   - Verify: `dotnet --version`

2. **Install Visual Studio 2022**
   - Download Community Edition: https://visualstudio.microsoft.com/
   - Select workloads:
     - .NET Multi-platform App UI development
     - .NET desktop development
     - Universal Windows Platform development

3. **Add MAUI Workload (if needed)**
   ```
   dotnet workload restore
   ```

### Project Setup

1. **Clone/Extract Project**
   - Extract to: `C:\Users\[YourUsername]\Desktop\playground_anon`

2. **Open in Visual Studio**
   - File → Open → Solution
   - Navigate to: `playground_anon.sln`
   - Click Open

3. **Restore Dependencies**
   - Visual Studio should auto-restore
   - Or run in Package Manager Console:
     ```
     dotnet restore
     ```

## Building the Project

### From Visual Studio
1. Select target framework dropdown (top of window)
2. Choose:
   - `net10.0-windows10.0.19041.0` for Desktop
   - `net10.0-android` for Android
3. Press F5 to run or Ctrl+Shift+B to build

### From Command Line

**Windows Desktop:**
```bash
cd C:\Users\[YourUsername]\Desktop\playground_anon
dotnet build -f net10.0-windows
dotnet run -f net10.0-windows
```

**Android Emulator:**
```bash
dotnet build -f net10.0-android
dotnet run -f net10.0-android
```

## First Run - Database Initialization

1. **App Launch**
   - First time you run, database is created automatically
   - Location: `%AppData%\playground_anon\playground_anon.db`
   - Windows: `C:\Users\[YourUsername]\AppData\Local\playground_anon\playground_anon.db`

2. **Verify Database Creation**
   - Check AppData folder exists
   - Should contain `playground_anon.db` SQLite file

## Testing the Application

### Create a Test User
1. Launch the app
2. Go to **Home** tab
3. Enter:
   - Username: `TestUser`
   - Bio: `This is a test bio`
4. Click **Create Profile**
5. User appears in the users list

### Send a Question
1. Go to **Home** tab
2. View created user in the list
3. (In a real scenario) Select user to ask question
4. Note: Question feature requires selecting from a dropdown

### View Questions/Answers
1. Go to **Inbox** tab
2. Select your user from dropdown
3. View unanswered questions
4. Click to answer

### Backup and Sync
1. Go to **Sync & Backup** tab
2. Click **Export Data**
3. File saved (location shown in alert)
4. Can be imported on another device

## Troubleshooting

### "Cannot find 'playground_anon' project"
- Ensure you're in the correct directory
- Run: `dotnet restore`

### Database Lock Error
- Close any file explorers accessing AppData
- Delete `playground_anon.db` if corrupted
- Restart the app

### XAML Errors in Pages
- Ensure all Pages are in correct namespace
- Check AppShell.xaml routes match page names
- Rebuild solution (Ctrl+Shift+B)

### NuGet Package Errors
- Clear NuGet cache: `nuget locals all -clear`
- Run: `dotnet restore`

### MAUI Workload Issues
```bash
dotnet workload update
dotnet workload restore
```

## Development Workflow

### Creating a New Page

1. **Create XAML file** in `Pages/` folder:
   ```xml
   <?xml version="1.0" encoding="utf-8" ?>
   <ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
                xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
                Title="New Page">
       <!-- Content here -->
   </ContentPage>
   ```

2. **Create Code-Behind** (same name + .cs):
   ```csharp
   namespace playground_anon.Pages;

   public partial class NewPage : ContentPage
   {
       public NewPage()
       {
           InitializeComponent();
       }
   }
   ```

3. **Add to AppShell.xaml**:
   ```xml
   <ShellContent Title="New Tab" Route="new" 
                 ContentTemplate="{DataTemplate local:Pages.NewPage}" />
   ```

### Adding Database Entities

1. **Create Model** in `Models/` folder
2. **Add DbSet** to `AppDbContext.cs`
3. **Configure relationships** in `OnModelCreating`
4. Rebuild - database updates automatically

### Creating a Service

1. **Create class** in `Services/` folder
2. **Inherit from appropriate pattern** (see existing services)
3. **Use dependency injection** if needed
4. **Add to ViewModel** that needs it

### Adding a ViewModel

1. **Create class** in `ViewModels/` folder
2. **Inherit from BaseViewModel**
3. **Implement INotifyPropertyChanged** patterns
4. **Bind to Page** via `BindingContext`

## Database Browser

To view/edit database during development:

### Option 1: Visual Studio Extension
- Install: **SQLite & SQL Server Toolbox**
- Open: `playground_anon.db`
- Browse tables and data

### Option 2: SQLite Browser
- Download: https://sqlitebrowser.org/
- Open: `playground_anon.db` file
- View tables, run queries

### Option 3: Command Line
```bash
sqlite3 "C:\Users\[YourUsername]\AppData\Local\playground_anon\playground_anon.db"

# Inside sqlite3:
.tables                    # List all tables
SELECT * FROM Users;       # View all users
SELECT * FROM Questions;   # View all questions
.quit                      # Exit
```

## Building for Deployment

### Windows Desktop Distribution

1. **Create Release Build**:
   ```bash
   dotnet publish -f net10.0-windows -c Release
   ```

2. **Output Location**:
   ```
   bin/Release/net10.0-windows/publish
   ```

3. **Create Installer** (Optional):
   - Use MSIX or WiX toolkit
   - Or distribute EXE directly

### Android APK Distribution

1. **Create Release Build**:
   ```bash
   dotnet publish -f net10.0-android -c Release
   ```

2. **Create Keystore** (first time):
   ```bash
   keytool -genkey -v -keystore playground_anon.keystore -keyalg RSA -keysize 2048 -validity 10000 -alias playgroundkey
   ```

3. **Configure in Project File** (.csproj):
   ```xml
   <AndroidKeyStore>true</AndroidKeyStore>
   <AndroidSigningKeyStore>true</AndroidSigningKeyStore>
   <AndroidSigningKeyAlias>playgroundkey</AndroidSigningKeyAlias>
   <AndroidSigningKeyPass>your_password</AndroidSigningKeyPass>
   <AndroidSigningStorePass>your_password</AndroidSigningStorePass>
   ```

4. **Build Signed APK**:
   ```bash
   dotnet publish -f net10.0-android -c Release
   ```

## Performance Optimization

### For Large Datasets
- Add pagination to question/answer lists
- Use filtered queries in services
- Implement virtual lists in CollectionView

### Database Performance
- Add indexes for frequently queried columns
- Batch operations when possible
- Use async/await for all database calls

## Code Quality

### Debugging
- Set breakpoints in code
- Use Debug → Start Debugging (F5)
- Watch variables in Debug window
- Use Debug Console for output

### Testing
```bash
# Add test project
dotnet new mstest -n playground_anon.Tests

# Run tests
dotnet test
```

## Useful Commands

```bash
# Clean build
dotnet clean
dotnet build

# Rebuild everything
dotnet rebuild

# Run specific target
dotnet run -f net10.0-windows

# Create new page
dotnet new maui-page -n MyPage

# Check for outdated packages
dotnet outdated

# Update packages
dotnet add package PackageName --version LatestVersion
```

## Documentation References

- [MAUI Documentation](https://learn.microsoft.com/maui/)
- [Entity Framework Core](https://learn.microsoft.com/ef/core/)
- [XAML in MAUI](https://learn.microsoft.com/dotnet/maui/xaml/)
- [SQLite with EF Core](https://learn.microsoft.com/ef/core/providers/sqlite/)

## Next Steps

1. Explore the codebase structure
2. Run the app and test features
3. Modify pages and services
4. Add more features as needed
5. Test on Android emulator
6. Build release versions

---

For issues, check README.md or review the service implementations.
