# Quick Start - Playground Anon

## 🚀 Get Up and Running in 5 Minutes

### Step 1: Open in Visual Studio (30 seconds)
1. Open **Visual Studio 2022**
2. File → Open → Solution
3. Navigate to: `C:\Users\ahmed\Desktop\playground_anon\playground_anon.sln`
4. Click **Open**
5. Wait for Visual Studio to load (projects auto-restore)

### Step 2: Build the Project (2 minutes)
```
Visual Studio Menu: Build → Rebuild Solution
Or: Press Ctrl+Shift+B
```

### Step 3: Run the App (1 minute)
```
Press F5 or Click the green "Start" button
Target should auto-select: net10.0-windows
```

### Step 4: Test a Feature (2 minutes)
1. **Home Tab**: Create a test user
   - Username: `TestUser`
   - Bio: `Testing the app`
   - Click "Create Profile"

2. **Create Another User**:
   - Username: `SecondUser`
   - Bio: `Second test user`
   - Click "Create Profile"

3. **Profile Tab**: 
   - Select `TestUser` from dropdown
   - View their profile

4. **Sync Tab**:
   - Click "Export Data"
   - See success message with filename

## 📁 File Structure Quick Guide

```
playground_anon/
├── playground_anon.sln              ← OPEN THIS IN VISUAL STUDIO
├── playground_anon.csproj           
├── README.md                        ← Project overview
├── SETUP.md                         ← Detailed setup guide
├── FEATURES.md                      ← All Ask.fm features
├── PROJECT_STRUCTURE.md             ← Code organization
├── QUICK_START.md                   ← This file
│
├── Models/                          ← Data structures
├── Data/                            ← Database (AppDbContext.cs)
├── Services/                        ← Business logic
├── ViewModels/                      ← UI logic (MVVM)
├── Pages/                           ← XAML UI pages
├── Converters/                      ← Data converters
└── Resources/                       ← App images, fonts, styles
```

## 🎯 Main Features

| Feature | Location | Instructions |
|---------|----------|---------------|
| Create User | Home Tab | Enter username & bio → Click "Create" |
| View Users | Home Tab | Scroll down to see all users |
| Ask Questions | Future | Will add in next phase |
| Answer Qs | Inbox Tab | Select user → Answer questions |
| View Profile | Profile Tab | Select user → See their profile |
| Backup Data | Sync Tab | Click "Export Data" |
| Restore Data | Sync Tab | Click "Import Data" → Select file |

## 🔧 Common Tasks

### I Want to...

**Run the app**
```
F5 in Visual Studio
```

**Build without running**
```
Ctrl+Shift+B in Visual Studio
```

**View database**
```
%AppData%\playground_anon\playground_anon.db
(Use SQLite Browser)
```

**Add a new page**
1. Create XAML in Pages/ folder
2. Create .cs code-behind
3. Add to AppShell.xaml
4. Rebuild

**Modify the database**
1. Edit Models/ files
2. Update AppDbContext.cs
3. Rebuild (auto-migration)

**Change the UI**
1. Edit XAML files in Pages/
2. Save (auto-reload)
3. Or rebuild if major changes

## 🐛 Troubleshooting

**App won't start**
- Rebuild solution (Ctrl+Shift+B)
- Check build errors in Error List
- Ensure .NET 10 SDK installed

**Database errors**
- Delete: `%AppData%\playground_anon\playground_anon.db`
- Restart app (auto-creates new DB)

**XAML errors**
- Rebuild solution
- Check Pages/ folder structure
- Ensure namespace matches

**Package errors**
- Clean: Build → Clean Solution
- Restore: `dotnet restore` in terminal

## 📚 Documentation Files

Read these in order:
1. **QUICK_START.md** (this file) - Get running fast
2. **README.md** - Understand what it does
3. **FEATURES.md** - See all Ask.fm features
4. **SETUP.md** - Deep dive setup & troubleshooting
5. **PROJECT_STRUCTURE.md** - Code organization

## 🎓 Learning Path

### Beginner
1. Open solution in Visual Studio
2. Run the app
3. Test creating users
4. Read README.md
5. Explore Pages/ folder

### Intermediate
1. Add a new property to User model
2. Update the database context
3. Add a UI field for the property
4. Test the change
5. Read FEATURES.md

### Advanced
1. Create a new page
2. Add to AppShell navigation
3. Create corresponding ViewModel
4. Implement data binding
5. Test all interactions

## 💡 Next Steps

After getting comfortable:

1. **Add Features**:
   - Direct user messaging
   - Question categories
   - Search functionality
   - Dark mode

2. **Improve UI**:
   - Better layouts
   - Custom styles
   - Animations
   - Icons

3. **Enhance Data**:
   - More user fields
   - Question metadata
   - Analytics tracking

4. **Deploy**:
   - Test on Android emulator
   - Build release versions
   - Share with others

## 🆘 Getting Help

1. **Check the docs**:
   - README.md - What is this?
   - FEATURES.md - How do features work?
   - SETUP.md - How do I set it up?
   - PROJECT_STRUCTURE.md - Where is the code?

2. **Review the code**:
   - Models/ - Data structures
   - Services/ - Business logic
   - ViewModels/ - UI logic
   - Pages/ - User interface

3. **Debug in Visual Studio**:
   - Set breakpoints
   - Use Debug → Windows → Locals
   - Check Output window
   - Step through code (F10/F11)

## ✅ Checklist - First Time Setup

- [ ] Visual Studio 2022 installed
- [ ] .NET 10 SDK installed
- [ ] Solution opened (playground_anon.sln)
- [ ] Project rebuilt (Ctrl+Shift+B)
- [ ] App runs without errors (F5)
- [ ] Can create a user
- [ ] Database file created in AppData
- [ ] All documentation reviewed

## 📞 Quick Reference

**Keyboard Shortcuts**
```
F5        - Run app
Shift+F5  - Stop debugging
F10       - Step over (debug)
F11       - Step into (debug)
Ctrl+Shift+B - Rebuild solution
Ctrl+K+C - Comment selection
Ctrl+K+U - Uncomment selection
```

**Navigation in VS**
```
Ctrl+O - Open file
Ctrl+Shift+O - Open type
Ctrl+G - Go to line
Ctrl+F - Find
Ctrl+H - Find & replace
```

**Build Commands**
```
Build → Build Solution          - Compile
Build → Rebuild Solution        - Clean + Compile
Build → Clean Solution          - Remove binaries
```

## 🎉 You're Ready!

Everything is set up and ready to go. Open the solution and start exploring!

```
C:\Users\ahmed\Desktop\playground_anon\playground_anon.sln
```

---

**Version**: 1.0
**Created**: June 2026
**Framework**: .NET MAUI
**Platforms**: Windows 10+, Android 21+
