# Fitness Tracker

A desktop application for logging workouts and following training progress.
Visual Programming course project: **Windows Forms, C#, .NET 10, SQLite + Entity Framework Core**.

![Dashboard](docs/screenshots/01-dashboard.png)

More screenshots are in [docs/ProjectOverview.md](docs/ProjectOverview.md).

## Features

- **Exercises**: add, edit, delete, search, filter by muscle group, sort by any column
- **Workouts**: master-detail editor (workout + exercises with sets, reps, weight), date filter, search
- **Progress**: line charts of max weight or volume per exercise, body weight tracking
- **Dashboard**: workouts this week, total volume, weekly streak, weekly volume chart, personal records
- **Reports**: per-exercise statistics for 7 / 30 / 90 days or all time
- **Export / import**: workouts and exercises as CSV or JSON, import exercises from CSV or JSON
- **Help / About** page, input validation with friendly messages, error handling everywhere

## Requirements

- Windows 10/11
- [.NET 10 SDK](https://dotnet.microsoft.com/download) (or Visual Studio 2022/2026 with the ".NET desktop development" workload)

## Run

Open `FitnessTracker.sln` in Visual Studio and press **F5**, or from a terminal:

```powershell
dotnet run --project FitnessTracker/FitnessTracker.csproj
```

The database is created automatically on first start (10 sample exercises are added) at
`%LocalAppData%\FitnessTracker\fitness.db`.

## Documentation

- [Project overview](docs/ProjectOverview.md)
- [User guide](docs/UserGuide.md)
- [Code explanation](docs/CodeExplanation.md)

## Project structure

```
FitnessTracker/
  Models/     Exercise, WorkoutSession, SessionExercise, BodyMetric
  Data/       FitnessDbContext (EF Core), DbInitializer (create + seed)
  Services/   ExerciseService, WorkoutService, StatsService, ExportService
  Forms/      MainForm + pages (Dashboard, Exercises, Workouts, Progress, Reports, About) + edit dialogs
              (designer-based forms have XxxForm.cs = logic and XxxForm.Designer.cs = visual layout)
  Helpers/    Theme, Validator, Msg, SortableGrid, BaseForm
```
