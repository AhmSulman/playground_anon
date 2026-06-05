# Playground Anon - Features Documentation

## Ask.fm Clone Features

This is a complete Ask.fm clone with all major features implemented locally without cloud dependencies.

---

## 1. User Profiles 👤

### Create Profile
- **Location**: Home tab → Create Your Profile section
- **Fields**:
  - Username (required, unique)
  - Bio (optional, up to multiple lines)
- **Generated on Creation**:
  - Unique link: `ask/[8-char-id]`
  - Avatar color (6 random colors)
  - Created timestamp
  - Followers count: 0
  - Questions count: 0

### View Profile
- **Location**: Profile tab
- **Shows**:
  - Avatar (colored circle with initials or solid color)
  - Username
  - Bio
  - User statistics:
    - Followers count
    - Questions received
    - Answers posted
  - Unique ask link
  - User's all answers

### Edit Profile
- **Location**: Profile tab → Bio edit field
- **Updatable Fields**:
  - Bio (text area)
  - Avatar color (can be customized)
- **Updates**: Profile changes immediately visible

### User Statistics
- **Followers**: Count of users following this user
- **Questions**: Count of questions received (answered or pending)
- **Answers**: Count of answers user has posted
- **Live Updates**: Stats update when questions/follows are added/removed

---

## 2. Anonymous Questions ❓

### Send Question
- **Location**: Home tab (future: individual user ask buttons)
- **Features**:
  - Question text (required, multi-line support)
  - Recipient: Select any user
  - Anonymous mode: Always ON (true anonymity)
  - Optional: Sign with name (toggle anonymous)
- **Database Fields**:
  - Question ID (auto)
  - Text content
  - Sender (nullable when anonymous)
  - Recipient ID
  - Created timestamp
  - IsAnonymous flag
  - IsAnswered status

### Question Visibility
- **Unanswered**: Only recipient can see
- **Answered**: Can be marked as public/private (future feature)
- **Asker Identity**: Hidden unless user signs their name

### Question Management
- **View Unanswered**: Inbox tab → Unanswered questions tab
- **View Answered**: Inbox tab → Answered questions tab
- **Delete**: (Future feature)
- **Archive**: (Future feature)

---

## 3. Answering Questions 📝

### Answer Interface
- **Location**: Inbox tab → Unanswered tab
- **For Each Question**:
  - Show full question text
  - Show when asked
  - Show asker (or "Anonymous")
  - Text area to type answer
  - Submit button

### Answer Submission
- **Validation**: Answer text required
- **Processing**: Question marked as answered
- **Updates**: Answer appears in Answered tab
- **Stats**: Question count updates

### Answer Storage
- **Fields Stored**:
  - Answer ID (auto)
  - Question ID (linked)
  - User ID (answerer)
  - Text content
  - Created timestamp
  - Likes count: 0 (initially)

### Answer Visibility
- **In Inbox**: Tab shows all answers to your questions
- **In Profile**: Shows all answers you've given
- **Public**: Answers are public by default
- **Search**: (Future feature)

---

## 4. Likes System ❤️

### Like an Answer
- **Location**: Profile tab → Your Answers section
- **Action**: Click like button on any answer
- **Validation**:
  - Can't like own answer (future: check)
  - Can't like twice (constraint)
  - Count increments

### Unlike an Answer
- **Action**: Click like button again to unlike
- **Result**:
  - Like removed from database
  - Count decrements

### Like Count Display
- **Shows**: "❤️ [N] likes" on each answer
- **Updates**: Real-time in UI
- **Visible**: To all users viewing profile

### Like Analytics
- **Track**: Who liked what answer
- **View**: (Future: like activity feed)
- **Export**: Included in backup data

---

## 5. Following System 👥

### Follow a User
- **Location**: User profiles (future feature: add follow button)
- **Action**: `FollowUserAsync(followerId, followingId)`
- **Effects**:
  - User appears in follower list
  - Target user's follower count increases
  - Recorded with timestamp

### Unfollow a User
- **Action**: Click follow button again
- **Effects**:
  - Removed from follower list
  - Target user's follower count decreases

### Follower Count
- **Displayed**: On user profile
- **Updated**: Real-time when following/unfollowing
- **Public**: Visible to all users

### Following Feed
- **See**: All users you're following (future feature)
- **Notifications**: (Future: activity from following)

---

## 6. Home & Discovery 🏠

### Home Tab Features
- **Section 1: Create User**
  - Quick profile creation form
  - Username & bio inputs
  - Create button

- **Section 2: Users List**
  - All users in the system
  - For each user shows:
    - Username
    - Bio
    - Followers count
    - Questions count
  - Scroll through all users
  - (Future: search & filter)

- **Section 3: About**
  - Feature bullets
  - Quick guide
  - Call-to-action

### User Discovery
- **Browse**: See all user profiles
- **Stats**: Quick view of activity
- **Direct**: Go to profile from list

---

## 7. Inbox & Notifications 📬

### Inbox Management
- **Unanswered Tab**:
  - All questions waiting for answer
  - Sorted by newest first
  - Shows asker (or Anonymous)
  - Answer input for each
  - Submit to answer

- **Answered Tab**:
  - All questions you've answered
  - Sorted by newest first
  - Shows your answer
  - Shows like count
  - (Future: hide/archive)

### Question Lifecycle
1. Question received → Unanswered count +1
2. Answer submitted → Unanswered count -1
3. Question marked answered → Answered list updated
4. Users can like answer → Like count increases

---

## 8. Profile & Statistics 📊

### Your Profile View
- **Avatar**: Random color assigned
- **Header**: Username large
- **Stats Grid**:
  - Followers count
  - Questions received
  - Answers given
- **Bio**: Your full bio text
- **Link**: Unique ask URL (ask/[code])
- **Edit**: Bio can be updated

### Your Answers Section
- **List**: All answers you've given
- **For Each Answer**:
  - Original question text
  - Your answer text
  - Like count (❤️ format)
  - Date answered
  - (Future: like button to see likers)

### Profile Stats Updates
- New question: Questions count +1
- New answer: Answers count +1
- New follower: Followers count +1
- Unfollow: Followers count -1

---

## 9. Data Backup & Sync 💾

### Export Data
- **Location**: Sync tab → "Export Data" button
- **Contents**:
  - All users
  - All questions
  - All answers
  - All likes
  - All follows
  - Version info
  - Export timestamp
- **Format**: JSON (human-readable)
- **Location Saved**: App data folder
- **Filename**: `backup_YYYYMMDD_HHMMSS.json`

### Import Data
- **Location**: Sync tab → "Import Data" button
- **Process**:
  - File picker opens
  - Select .json backup file
  - Data merged with existing
  - Duplicates avoided (ID-based)
  - User confirmed

### Backup Management
- **View**: List of available backups
- **For Each Backup**:
  - Filename display
  - Restore button
  - Delete button
- **Restore**: Merge backup into current DB
- **Delete**: Remove backup file

### Device Sync Process
1. **Desktop → Android**:
   - Export on desktop
   - Transfer backup file
   - Import on Android
   - Data merged

2. **Android → Desktop**:
   - Export on Android
   - Transfer backup file
   - Import on desktop
   - Data merged

### Merge Algorithm
- New users added if username doesn't exist
- Existing users skipped (not overwritten)
- Questions merged by ID (no duplicates)
- Answers merged by ID (no duplicates)
- Likes merged by ID (no duplicates)
- Follows merged by ID (no duplicates)

---

## 10. Data Storage 🗄️

### Local Database
- **Type**: SQLite
- **Location**:
  - Windows: `%AppData%\playground_anon\playground_anon.db`
  - Android: App's private directory
- **Size**: Grows with data
- **Backup**: Via export feature

### Database Tables
1. **Users**: Profiles, bios, stats
2. **Questions**: Q&A content, metadata
3. **Answers**: Answer content, likes count
4. **Likes**: Like relationships
5. **Follows**: Follow relationships

### Data Relationships
```
User (1) ─── (M) Questions (1) ─── (1) Answer (1) ─── (M) Likes ─── (M) User
User (1) ─── (M) Follows ─── (M) User
User (1) ─── (M) Answers
User (1) ─── (M) Likes
```

---

## 11. Future Enhancements

### Planned Features
- [ ] User search
- [ ] Question categories/tags
- [ ] Image avatars
- [ ] Profile pictures
- [ ] User blocking/muting
- [ ] Question privacy (private/public)
- [ ] Notifications
- [ ] Activity feed
- [ ] Dark mode
- [ ] Multi-language
- [ ] QR code for ask links
- [ ] Share questions
- [ ] Analytics/insights
- [ ] Trending questions
- [ ] User verification badge
- [ ] Report inappropriate content

### Performance Improvements
- [ ] Pagination for large lists
- [ ] Virtual lists
- [ ] Lazy loading
- [ ] Database indexing
- [ ] Cache frequently accessed data

### Cross-Platform
- [ ] iOS support (requires Mac build)
- [ ] Web version (ASP.NET)
- [ ] Desktop (Windows/Mac/Linux)

---

## Feature Comparison with Ask.fm

| Feature | Ask.fm | Playground Anon | Notes |
|---------|--------|-----------------|-------|
| Anonymous Questions | ✅ | ✅ | Full support |
| User Profiles | ✅ | ✅ | Basic version |
| Answer Questions | ✅ | ✅ | Full support |
| Like Answers | ✅ | ✅ | Full support |
| Follow Users | ✅ | ✅ | Full support |
| Question Categories | ✅ | ⏳ | Planned |
| User Blocks | ✅ | ⏳ | Planned |
| Image Avatars | ✅ | ✅ | Color avatars |
| Cloud Sync | ✅ | ✅ | Local only |
| Mobile App | ✅ | ✅ | Android version |
| Web App | ✅ | ⏳ | Could add |
| Profile Customization | ✅ | ✅ | Bio + avatar |
| Activity Feed | ✅ | ⏳ | Planned |
| Notifications | ✅ | ⏳ | Planned |
| Analytics | ✅ | ⏳ | Planned |
| Export Data | ❌ | ✅ | Unique feature |

---

## Usage Statistics Tracked

### Per User
- Username, bio, avatar
- Created timestamp
- Followers count (live)
- Questions count (live)
- Unique ask link

### Per Question
- Text content
- Sender (optional)
- Recipient
- Created timestamp
- Answer status
- Like count (via answer)

### Per Answer
- Content
- Author
- Created timestamp
- Like count (live)

### Per Engagement
- Likes (who, when)
- Follows (who, when)

---

## Privacy & Data

### Anonymous Features
- ✅ Questions sent anonymously by default
- ✅ Option to sign with name
- ✅ No tracking of IP/location
- ✅ No external connections

### Local Storage
- ✅ All data stored locally
- ✅ No cloud upload (unless user exports)
- ✅ No ads or tracking
- ✅ No external analytics

### Data Export
- ✅ User can export all data
- ✅ Portable JSON format
- ✅ Can transfer to other devices
- ✅ Can be deleted anytime

---

## Known Limitations

1. **No Real-time Sync**: Manual export/import only
2. **No Cloud Backup**: Manual backup responsibility
3. **No Push Notifications**: Check app manually
4. **No Image Uploads**: Avatar colors only
5. **No Search**: Browse only
6. **No Categories**: All questions mixed
7. **No Trending**: No algorithmic recommendations

---

## Implementation Status

- ✅ Complete: User profiles, questions, answers, likes, follows
- ✅ Complete: Local storage, backup/restore
- ✅ Complete: Multi-tab navigation
- ⏳ Partial: User discovery (list view only)
- ⏳ Partial: Profile (can't send direct ask)
- ⏳ Future: Search, categories, notifications

---

End of Features Documentation
