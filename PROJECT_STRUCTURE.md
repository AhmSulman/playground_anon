# Playground Anon - Project Structure & File Guide

## Directory Structure

```
playground_anon/
│
├── 📄 playground_anon.sln                 ← Solution file (open in Visual Studio)
├── 📄 playground_anon.csproj              ← Project configuration
├── 📄 README.md                           ← Project overview
├── 📄 SETUP.md                            ← Setup & installation guide
├── 📄 PROJECT_STRUCTURE.md                ← This file
│
├── Models/                                ← Data Models
│   ├── User.cs                            User entity with followers/questions
│   ├── Question.cs                        Question entity (anonymous Q&A)
│   ├── Answer.cs                          Answer entity with likes count
│   ├── Like.cs                            Like entity for answers
│   └── Follow.cs                          Follow relationship between users
│
├── Data/                                  ← Database Layer
│   └── AppDbContext.cs                    EF Core DbContext with SQLite
│
├── Services/                              ← Business Logic Layer
│   ├── UserService.cs                     User CRUD & follow management
│   ├── QuestionService.cs                 Q&A & like management
│   └── DataSyncService.cs                 Export/Import backup functionality
│
├── ViewModels/                            ← MVVM ViewModels
│   ├── BaseViewModel.cs                   Base class with INotifyPropertyChanged
│   ├── HomeViewModel.cs                   Home page & user management
│   └── QuestionViewModel.cs               Questions & answers logic
│
├── Pages/                                 ← XAML UI Pages
│   ├── HomePage.xaml                      Create users, view all users
│   ├── HomePage.xaml.cs                   Code-behind for HomePage
│   ├── QuestionsPage.xaml                 Ask/answer questions interface
│   ├── QuestionsPage.xaml.cs              Code-behind for QuestionsPage
│   ├── ProfilePage.xaml                   User profile & answers view
│   ├── ProfilePage.xaml.cs                Code-behind for ProfilePage
│   ├── SyncPage.xaml                      Backup & restore interface
│   └── SyncPage.xaml.cs                   Code-behind for SyncPage
│
├── Converters/                            ← XAML Value Converters
│   ├── IsZeroConverter.cs                 Converts count to boolean visibility
│   ├── ColorConverter.cs                  Converts hex color strings to Color
│   └── FileNameConverter.cs               Extracts filename from full path
│
├── AppShell.xaml                          ← Main navigation shell
├── AppShell.xaml.cs                       ← Shell code-behind
├── App.xaml                               ← App resources & converters
├── App.xaml.cs                            ← App startup & database init
├── MauiProgram.cs                         ← MAUI configuration
│
├── MainPage.xaml                          ← Default entry page (unused, using AppShell)
├── MainPage.xaml.cs                       ← Default page code-behind
│
└── Resources/                             ← App resources
    ├── Fonts/                             Custom fonts
    ├── Images/                            App images/icons
    └── Styles/                            XAML style resources
        ├── Colors.xaml                    Color definitions
        └── Styles.xaml                    Default control styles
```

## File Descriptions

### Root Files

**playground_anon.sln**
- Visual Studio solution file
- Lists projects to build
- Used to open entire solution in Visual Studio

**playground_anon.csproj**
- Project configuration
- NuGet package references
- Target frameworks: Windows, Android
- App version and metadata

**README.md**
- High-level project overview
- Features list
- Architecture explanation
- Database schema

**SETUP.md**
- Step-by-step setup instructions
- Prerequisites installation
- Troubleshooting guide
- Development workflow

### Models/ - Data Entities

**User.cs**
```csharp
Properties:
- Id, Username, Bio, Avatar (hex color)
- CreatedAt, FollowersCount, QuestionsCount
- UniqueLink (ask/[random])
- Collections: ReceivedQuestions, Answers, Likes, Following
```

**Question.cs**
```csharp
Properties:
- Id, Text, AskerUserId (nullable), RecipientUserId
- CreatedAt, IsAnonymous, IsAnswered
- Navigation: AskerUser, RecipientUser, Answer
```

**Answer.cs**
```csharp
Properties:
- Id, QuestionId, UserId, Text
- CreatedAt, LikesCount
- Navigation: Question, User, Likes collection
```

**Like.cs**
```csharp
Properties:
- Id, UserId, AnswerId, CreatedAt
- Navigation: User, Answer
Constraint: Unique on (UserId, AnswerId)
```

**Follow.cs**
```csharp
Properties:
- Id, FollowerId, FollowingId, CreatedAt
- Navigation: Follower, Following
Constraint: Unique on (FollowerId, FollowingId)
```

### Data/

**AppDbContext.cs**
- Entity Framework Core DbContext
- Configures SQLite connection
- Defines all DbSets
- Configures relationships and constraints
- Automatically creates DB on first run
- Location: `%AppData%\playground_anon\playground_anon.db`

### Services/

**UserService.cs** (~120 lines)
```csharp
Methods:
- CreateUserAsync(username, bio) → User
- GetUserByIdAsync(id) → User
- GetUserByUsernameAsync(username) → User
- GetAllUsersAsync() → List<User>
- UpdateUserAsync(id, bio, avatar) → User
- FollowUserAsync(followerId, followingId) → bool
- UnfollowUserAsync(followerId, followingId) → bool
- IsFollowingAsync(followerId, followingId) → bool
```

**QuestionService.cs** (~150 lines)
```csharp
Methods:
- CreateQuestionAsync(recipientId, text, askerId, isAnonymous) → Question
- GetUnansweredQuestionsAsync(userId) → List<Question>
- GetAnsweredQuestionsAsync(userId) → List<Question>
- GetQuestionByIdAsync(id) → Question
- AnswerQuestionAsync(questionId, userId, answerText) → Answer
- GetAnswerByIdAsync(id) → Answer
- LikeAnswerAsync(userId, answerId) → bool
- UnlikeAnswerAsync(userId, answerId) → bool
- HasLikedAnswerAsync(userId, answerId) → bool
- GetUserAnswersAsync(userId) → List<Answer>
```

**DataSyncService.cs** (~130 lines)
```csharp
Methods:
- ExportDataAsync() → string (file path)
- ImportDataAsync(filePath) → bool
- GetAvailableBackups() → List<string>
- DeleteBackupAsync(filePath) → bool
Features:
- JSON export with timestamps
- Merge import (avoids duplicates)
- Backup folder in AppData
```

### ViewModels/

**BaseViewModel.cs** (~40 lines)
```csharp
Base class for all ViewModels:
- INotifyPropertyChanged implementation
- IsLoading property
- ErrorMessage property
- OnPropertyChanged() & SetProperty() methods
```

**HomeViewModel.cs** (~90 lines)
```csharp
Properties:
- CurrentUser, Users (ObservableCollection)
Methods:
- LoadCurrentUserAsync(userId)
- LoadAllUsersAsync()
- CreateUserAsync(username, bio)
- UpdateProfileAsync(bio, avatar)
```

**QuestionViewModel.cs** (~120 lines)
```csharp
Properties:
- UnansweredQuestions, AnsweredQuestions
- UserAnswers, SelectedQuestion
Methods:
- LoadQuestionsAsync(userId)
- LoadUserAnswersAsync(userId)
- SendQuestionAsync(recipientId, text, isAnonymous, askerId)
- AnswerQuestionAsync(questionId, answerText)
- LikeAnswerAsync(answerId)
- UnlikeAnswerAsync(answerId)
```

### Pages/ - UI Pages

**HomePage.xaml & HomePage.xaml.cs**
- User creation form
- Users list display
- About section
- Features list

**QuestionsPage.xaml & QuestionsPage.xaml.cs**
- User selection dropdown
- Tabbed interface:
  - Unanswered tab: Questions to answer
  - Answered tab: Answered questions view
- Answer input & submit

**ProfilePage.xaml & ProfilePage.xaml.cs**
- User profile selection
- Profile card with avatar
- User statistics
- Bio edit functionality
- User's answers list

**SyncPage.xaml & SyncPage.xaml.cs**
- Export data button
- Import data button
- Available backups list
- Restore/delete backup options
- Instructions section

### Converters/

**IsZeroConverter.cs**
```csharp
Converts: int count → bool
Usage: Show "No items" label when count == 0
```

**ColorConverter.cs**
```csharp
Converts: string hex (e.g., "FF6B6B") → Color
Usage: Avatar background colors
```

**FileNameConverter.cs**
```csharp
Converts: string filePath → string fileName
Usage: Display backup file names
```

### App Configuration Files

**App.xaml**
- Application-level resources
- Converter definitions
- Merged style dictionaries
- Color definitions

**App.xaml.cs**
- App class inheriting from Application
- Database initialization on startup
- Window creation

**AppShell.xaml**
- Navigation structure
- Tab bar with 4 tabs:
  - Home → HomePage
  - Inbox → QuestionsPage
  - Profile → ProfilePage
  - Sync → SyncPage

**MauiProgram.cs**
- MAUI app builder configuration
- Font loading
- Debug logging setup

## Key Features by File

### User Management
- **Create Profile**: HomeViewModel → UserService
- **View Profiles**: HomeViewModel → UserService
- **Update Profile**: ProfilePage → HomeViewModel

### Q&A System
- **Ask Questions**: HomePage → QuestionService
- **Answer Questions**: QuestionsPage → QuestionViewModel
- **View Answers**: ProfilePage → QuestionViewModel

### Engagement
- **Like Answers**: QuestionViewModel → QuestionService
- **Follow Users**: HomeViewModel → UserService
- **View Stats**: ProfilePage → HomeViewModel

### Data Sync
- **Export Data**: SyncPage → DataSyncService
- **Import Data**: SyncPage → DataSyncService
- **Backup Management**: SyncPage → DataSyncService

## Code Organization Principles

1. **Models** → Pure data structures (Entity Framework)
2. **Services** → Database operations & business logic
3. **ViewModels** → UI state & command handling
4. **Pages** → UI presentation & user interaction
5. **Converters** → Data formatting for display

## Building the Project

```bash
# Restore packages
dotnet restore

# Build for Windows
dotnet build -f net10.0-windows

# Build for Android
dotnet build -f net10.0-android

# Run on Windows
dotnet run -f net10.0-windows

# Run on Android
dotnet run -f net10.0-android
```

## Database Location

**Windows**: `C:\Users\[YourUsername]\AppData\Local\playground_anon\playground_anon.db`
**Android**: App's private storage directory

## Total Lines of Code

- Models: ~100 lines
- Services: ~400 lines
- ViewModels: ~300 lines
- Pages (XAML): ~600 lines
- Pages (C#): ~200 lines
- Converters: ~60 lines
- Configuration: ~50 lines
- **Total: ~1,700 lines**

---

This structure provides a clean separation of concerns and follows MAUI best practices.
