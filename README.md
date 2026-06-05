# Playground Anon - Ask.fm Clone

A cross-platform .NET MAUI application for anonymous Q&A with full local data storage and device synchronization.

## Features

### Core Functionality
- 👤 **User Profiles**: Create and manage user profiles with bio and unique links
- ❓ **Anonymous Questions**: Send and receive anonymous questions  
- 📝 **Answer Questions**: Respond to questions received in your inbox
- ❤️ **Like Answers**: Like and engage with answers
- 👥 **Follow Users**: Follow your favorite users and track their activity
- 📊 **User Stats**: View followers count, questions count, and answer count

### Data Management
- 💾 **Local Storage**: All data stored locally in SQLite database
- 📱 **Device Sync**: Export/Import data between desktop and Android devices
- 🔒 **Privacy**: No cloud connectivity - complete local control
- ⏰ **Timestamps**: All actions tracked with creation dates

### Platforms
- **Desktop**: Windows 10.0.17763.0+ using .NET MAUI
- **Mobile**: Android 21+ using .NET MAUI

## Project Structure

```
playground_anon/
├── Models/                 # Data models
│   ├── User.cs
│   ├── Question.cs
│   ├── Answer.cs
│   ├── Like.cs
│   └── Follow.cs
├── Data/
│   └── AppDbContext.cs    # Entity Framework Core database context
├── Services/              # Business logic
│   ├── UserService.cs     # User management
│   ├── QuestionService.cs # Q&A operations
│   └── DataSyncService.cs # Backup/Restore
├── ViewModels/            # MVVM ViewModels
│   ├── BaseViewModel.cs
│   ├── HomeViewModel.cs
│   └── QuestionViewModel.cs
├── Pages/                 # UI Pages
│   ├── HomePage.xaml      # Home & user creation
│   ├── QuestionsPage.xaml # Q&A inbox
│   ├── ProfilePage.xaml   # User profile
│   └── SyncPage.xaml      # Backup/Restore
├── Converters/            # XAML value converters
├── AppShell.xaml          # Navigation shell
├── App.xaml               # Application resources
└── playground_anon.csproj # Project configuration
```

## Getting Started

### Prerequisites
- .NET 10.0 SDK or later
- Visual Studio 2022 or later (with MAUI workload)
- Or Visual Studio Code with C# extensions

### Installation

1. Open the solution in Visual Studio:
   ```
   playground_anon.sln
   ```

2. Restore NuGet packages:
   ```
   dotnet restore
   ```

3. Build the project:
   ```
   dotnet build
   ```

### Running the Application

**Windows Desktop:**
```
dotnet build -f net10.0-windows
dotnet run -f net10.0-windows
```

**Android:**
```
dotnet build -f net10.0-android
dotnet run -f net10.0-android
```

## Database Schema

### Users Table
- Id (PK)
- Username
- Bio
- Avatar (hex color)
- CreatedAt
- FollowersCount
- QuestionsCount
- UniqueLink

### Questions Table
- Id (PK)
- Text
- AskerUserId (FK, nullable)
- RecipientUserId (FK)
- CreatedAt
- IsAnonymous
- IsAnswered

### Answers Table
- Id (PK)
- QuestionId (FK)
- UserId (FK)
- Text
- CreatedAt
- LikesCount

### Likes Table
- Id (PK)
- UserId (FK)
- AnswerId (FK)
- CreatedAt
- Unique constraint on (UserId, AnswerId)

### Follows Table
- Id (PK)
- FollowerId (FK)
- FollowingId (FK)
- CreatedAt
- Unique constraint on (FollowerId, FollowingId)

## Usage Guide

### Creating a Profile
1. Go to Home tab
2. Enter username and bio
3. Click "Create Profile"
4. Profile appears in the users list

### Asking Questions
1. Go to Home tab
2. Find the user you want to ask
3. Navigate to their profile (from another user list view)
4. Type question and send (anonymous by default)

### Answering Questions
1. Go to Inbox tab
2. Select your user from dropdown
3. View unanswered questions in the "Unanswered" tab
4. Type your answer and click "Answer"

### Liking Answers
1. Go to Profile tab
2. Select your user
3. View your answers in the profile
4. Like button available next to each answer

### Syncing Between Devices

**Export Data:**
1. Go to Sync & Backup tab
2. Click "Export Data"
3. File saved to app data directory
4. Can be shared via file transfer

**Import Data:**
1. Go to Sync & Backup tab
2. Click "Import Data"
3. Select a backup .json file
4. Data merged with existing data

## Technologies Used

- **.NET MAUI**: Cross-platform UI framework
- **Entity Framework Core**: ORM for database
- **SQLite**: Local database
- **C#**: Programming language
- **XAML**: UI markup language

## Architecture

### MVVM Pattern
- **Models**: Data models with EF Core
- **ViewModels**: Business logic and state management
- **Views**: XAML pages with data binding

### Services Layer
- **UserService**: User CRUD operations
- **QuestionService**: Q&A management
- **DataSyncService**: Export/Import functionality

### Database
- SQLite local database stored in app data directory
- Automatic migration on app startup
- Foreign key constraints enforced

## Known Limitations

- No cloud sync (by design - local only)
- Backup files must be manually transferred between devices
- No image support for avatars (using hex color codes)
- No push notifications
- No real-time updates

## Future Enhancements

- [ ] Image avatars with local file storage
- [ ] Search functionality
- [ ] Question categories/tags
- [ ] User blocking/muting
- [ ] Analytics and insights
- [ ] Dark mode support
- [ ] Multi-language support
- [ ] Share questions via QR code

## Development Notes

### Adding New Features
1. Add models to Models folder
2. Update AppDbContext with new DbSets
3. Create service in Services folder
4. Add ViewModel in ViewModels folder
5. Create XAML page in Pages folder
6. Register in AppShell.xaml

### Database Migrations
Since we're using local SQLite, migrations are automatic. The AppDbContext ensures the database schema is created on first run.

### Building for Production
- Desktop: Use Release configuration for best performance
- Android: Generate signed APK for distribution

## License

This project is provided as-is for educational purposes.

## Support

For issues or questions:
1. Check the existing code structure
2. Review the Services layer implementation
3. Ensure database is initialized properly

---

**Version**: 1.0
**Last Updated**: June 2026
