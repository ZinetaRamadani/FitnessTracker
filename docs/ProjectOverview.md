# Project Overview: Fitness Tracker

## Purpose
Fitness Tracker lets a user record gym workouts (exercises, sets, reps, weight), and then
shows how their strength and training volume change over time.

## Technology
| Item | Choice |
|---|---|
| Language / UI | C#, Windows Forms |
| Runtime | .NET 10 |
| Persistence | SQLite through Entity Framework Core 10 (code first) |
| Charts | ScottPlot (WinForms control) |
| Export / import | CSV and JSON (System.Text.Json, own CSV parser) |

## How the project meets the requirements

| Requirement | Where |
|---|---|
| 1 main form + 2 or more other forms | `MainForm`; pages `DashboardForm`, `ExercisesForm`, `WorkoutsForm`, `ProgressForm`, `ReportsForm`, `AboutForm`; dialogs `ExerciseEditForm`, `WorkoutEditForm` |
| Functional navigation | Sidebar in `MainForm`; each page is loaded as an embedded child form |
| Database persistence (SQLite + EF Core) | `Data/FitnessDbContext.cs`, services in `Services/` |
| CRUD | Exercises, workouts (with entries), body weight measurements |
| Search / filtering | Exercises: text + muscle group. Workouts: text + date range. Reports: period |
| Sorting | Click a column header in any grid (`SortableGrid<T>`) |
| Data display | `DataGridView`, `ListView`, `ListBox`, charts |
| Input validation with friendly messages | `Helpers/Validator.cs`, `MessageBox` through `Helpers/Msg.cs` |
| Event-driven interaction | Button clicks, selection changes, `Load` events, text change with debounce timer, double-click to edit |
| Error handling | `try/catch` around every database and file operation; global `ThreadException` handler in `Program.cs` |
| Export / import (JSON/CSV) | `Services/ExportService.cs`, Reports page |
| Help / About | `AboutForm` |
| Async operations | All database and file operations use `async/await`, so the UI does not freeze |

## Exceptional-project criteria

- **Architecture**: layers Models / Data / Services / Forms / Helpers. Forms never touch the database directly, only services.
- **Enhanced functionality**: dashboard, charts, personal records, weekly streak, body weight tracking, reports.
- **Multi-entity relations**: `Exercise` and `WorkoutSession` are connected many-to-many through `SessionExercise`.
- **UI/UX**: forms designed with the Visual Studio Designer (`*.Designer.cs`), one shared `Theme`, consistent colors/fonts/spacing, high-DPI aware layout.
- **Stability**: validation on every input, duplicate checks, protected deletes (an exercise used in a workout cannot be deleted), friendly error messages.

## Data model

```
Exercise (Id, Name [unique], MuscleGroup, Equipment)
    1 ---- * SessionExercise (Id, SessionId, ExerciseId, Sets, Reps, WeightKg)
WorkoutSession (Id, Date, DurationMinutes, Notes)
    1 ---- * SessionExercise

BodyMetric (Id, Date, WeightKg)
```

Deleting a workout deletes its entries (cascade). Deleting an exercise that is used in a workout is refused (restrict).

## Screenshots
### Dashboard
Summary cards, weekly volume chart and personal records.

![Dashboard](screenshots/01-dashboard.png)

### Exercises
List with search, muscle-group filter and sortable columns.

![Exercises](screenshots/02-exercises.png)

![Add exercise dialog](screenshots/03-exercise-add.png)

### Workouts
Workout list with search and date filters; the editor lets you add several exercises (sets, reps, weight) to one workout.

![Workouts](screenshots/04-workouts.png)

![Workout editor](screenshots/05-workout-editor.png)

### Progress
Progress chart per exercise, and body weight tracking.

![Exercise progress](screenshots/06-progress.png)

![Body weight](screenshots/09-body-weight.png)

### Reports
Statistics per exercise with CSV/JSON export and exercise import.

![Reports](screenshots/07-reports.png)

### Help / About
![Help / About](screenshots/08-about.png)
