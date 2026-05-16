# Tournament Bracket Manager 🏆

A **C# WinUI 3** desktop application for managing Cricket, Football, and Esports tournaments with auto-generated brackets, live standings, role-based access, and player statistics.

> **UET Lahore · Institute of Data Science · SE Section-C · 2025**
> Team: Abdullah (137), Ashhad Ahmed (151), M. Hozaifa Ali (148), Hashmatullah Zia (165)

---

## ✨ Features

- **Multi-sport support** — Cricket, Football, Esports with sport-specific scoring
- **Auto bracket generation** — Single Elimination, Round Robin formats
- **Live standings** — auto-updated by database triggers after each result
- **Role-based access** — Admin, Referee, TeamCaptain, Viewer
- **Visual bracket tree** — Canvas-drawn tournament brackets with connector lines
- **Player leaderboards** — sport-aware stat aggregation with MVP tracking
- **Charts** — LiveCharts2 bar charts for wins distribution
- **Modern UI** — Mica Alt backdrop, glassmorphism cards, Fluent icons, smooth animations

---

## 🛠 Tech Stack

| Layer | Technology |
|---|---|
| UI | C# WinUI 3 (Windows App SDK) |
| App Logic | C# — plain loops, `List<T>`, no LINQ |
| Database | Supabase (PostgreSQL) |
| Charts | LiveChartsCore.SkiaSharpView.WinUI |
| JSON | Newtonsoft.Json |

---

## 📁 Project Structure

```
projectUNI/
├── supabase_schema.sql          ← Run this in Supabase SQL Editor
├── projectUNI.slnx              ← Solution file
└── projectUNI/
    └── projectUNI/
        ├── Models/              ← 9 data models (Tournament, Team, Player, etc.)
        ├── Services/            ← 7 service classes (CRUD via Supabase)
        ├── Helpers/             ← SessionManager + FormatHelper
        ├── Views/               ← 9 pages (Login, Dashboard, Tournaments, etc.)
        ├── SupabaseClient.cs    ← Singleton Supabase client
        ├── App.xaml             ← Global resources + theme
        ├── MainWindow.xaml      ← NavigationView shell with Mica Alt
        └── appsettings.json     ← Supabase URL + key (update before running)
```

---

## 🚀 Setup

### 1. Clone the repo
```bash
git clone https://github.com/YOUR_USERNAME/TournamentBracketManager.git
cd TournamentBracketManager
```

### 2. Set up Supabase
1. Create a new project at [supabase.com](https://supabase.com)
2. Go to **SQL Editor** → paste the contents of `supabase_schema.sql` → **Run**
3. Copy your **Project URL** and **anon key** from Settings → API

### 3. Configure the app
Open `projectUNI/projectUNI/SupabaseClient.cs` and replace:
```csharp
string url = "https://YOUR_PROJECT.supabase.co";
string key = "YOUR_ANON_KEY";
```

Also update `appsettings.json` with the same values.

### 4. Build and run
```bash
dotnet restore
dotnet build
```
Or open `projectUNI.slnx` in **Visual Studio 2022** and press F5.

---

## 👤 Default Login Credentials

| Username | Password | Role |
|---|---|---|
| `admin` | `admin123` | Admin |
| `referee1` | `ref123` | Referee |
| `viewer1` | `view123` | Viewer |

---

## 📋 Role Permissions

| Feature | Admin | Referee | Captain | Viewer |
|---|---|---|---|---|
| Create tournament | ✅ | ❌ | ❌ | ❌ |
| Add/delete team | ✅ | ❌ | ❌ | ❌ |
| Add/delete player | ✅ | ❌ | Own team | ❌ |
| Generate fixtures | ✅ | ❌ | ❌ | ❌ |
| Enter result | ✅ | ✅ | ❌ | ❌ |
| Flag dispute | ✅ | ✅ | ❌ | ❌ |
| View standings | ✅ | ✅ | ✅ | ✅ |
| View leaderboard | ✅ | ✅ | ✅ | ✅ |
| View bracket | ✅ | ✅ | ✅ | ✅ |

---

## 🙏 Acknowledgements

- [Supabase](https://supabase.com) — open-source Firebase alternative powering the backend
- [LiveChartsCore](https://livecharts.dev) — charting library for the wins distribution view
- [Windows App SDK](https://github.com/microsoft/WindowsAppSDK) — WinUI 3 runtime and Mica backdrop
- [Newtonsoft.Json](https://www.newtonsoft.com/json) — JSON serialization for API responses
- UET Lahore, Institute of Data Science — for the coursework opportunity

---

## 📄 License

This project is for educational purposes — UET Lahore SE coursework.
