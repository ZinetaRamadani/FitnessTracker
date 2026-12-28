# Code Explanation

## Architecture

```
Forms (UI)  ->  Services (logic + queries)  ->  Data (EF Core / SQLite)  ->  Models
                     ^
               Helpers (Theme, Validator, Msg, SortableGrid, BaseForm)
```

Forms only talk to services. Services create a short-lived `FitnessDbContext` per operation
(`await using var db = new FitnessDbContext()`), so there is no shared state and no long-lived connection.

## Models (`Models/`)
- `Exercise`: name (unique), muscle group, equipment.
- `WorkoutSession`: date, duration, notes, list of entries.
- `SessionExercise`: join entity between session and exercise, holding sets, reps and weight. `Volume` (sets x reps x weight) is a computed, non-mapped property.
- `BodyMetric`: date and body weight.

## Data (`Data/`)
- `FitnessDbContext`: DbSets, unique index on `Exercise.Name`, delete rules (workout -> entries cascade; exercise -> entries restrict). The SQLite file is in `%LocalAppData%\FitnessTracker\fitness.db`; the environment variable `FITNESS_DB_PATH` can override it (used for testing).
- `DbInitializer`: `EnsureCreated()` and seeds 10 exercises on first run.

## Services (`Services/`)
- `ExerciseService`: list with search/filter, add, update, delete (throws `InvalidOperationException` if the exercise is used), duplicate-name check, bulk add for import.
- `WorkoutService`: list sessions with date/text filter, load one, save (insert or replace entries inside a transaction), delete, body weight CRUD.
- `StatsService`: dashboard data (totals, favourite exercise, weekly streak, weekly volume, personal records), progress points per exercise, per-exercise summaries. Records are grouped by `ExerciseId`.
- `ExportService`: CSV/JSON export of workouts and exercises, import of exercises. Contains a small RFC-4180 CSV parser (quotes, commas inside fields).

## Forms (`Forms/`)
Most forms are built with the **Visual Studio Windows Forms Designer**. Each designer-based form has two files (a `partial class`):

- `XxxForm.Designer.cs`: generated layout (controls, sizes, colors, event wiring). Edit it visually: double-click the form in Solution Explorer.
- `XxxForm.cs`: our code: event handlers and logic.

All forms are designer-based: `MainForm`, `DashboardForm`, `ExercisesForm`, `ExerciseEditForm`, `WorkoutsForm`, `WorkoutEditForm`, `ProgressForm`, `ReportsForm`, `AboutForm`.

The chart controls (ScottPlot) are created in code and placed inside an empty `Panel` that is drawn in the designer (`pnlChartCard`, `pnlExerciseChart`, `pnlBodyChart`). This keeps the designer simple and reliable.

- `MainForm`: sidebar with navigation buttons (each button has its own `Click` handler). `Navigate()` creates the chosen page as a borderless child form (`TopLevel = false`), disposes the previous one and docks the new one in the content panel.
- Pages: `DashboardForm`, `ExercisesForm`, `WorkoutsForm`, `ProgressForm`, `ReportsForm`, `AboutForm`. Each loads its data in the `Load` event with `async/await`.
- Dialogs: `ExerciseEditForm`, `WorkoutEditForm`. `WorkoutEditForm` is a master-detail editor: workout fields on top, a `BindingList<EntryRow>` of exercises below.

Naming convention for controls: prefix + purpose (`btnAdd`, `txtSearch`, `cmbMuscle`, `gridExercises`, `lblCount`, `pnlToolbar`, `dtpFrom`, `nudSets`, `tmrSearch`).

## Helpers (`Helpers/`)
- `Theme`: shared colors and fonts, grid styling (`StyleGrid`) and the `MakePage` helper that turns a form into an embeddable page.
- `Validator`: returns an error message or `null` for each rule (name length, sets/reps/weight ranges, date not in the future...).
- `Msg`: wrappers around `MessageBox` (info, warning, error, confirm, unexpected-failure).
- `SortableGrid<T>`: binds a list to a `DataGridView` and sorts by clicked column header using reflection, toggling ascending/descending and showing the sort glyph.
- `BaseForm`: scales controls once on load by the screen DPI (the layout is written for 96 DPI), so the UI is correct on high-DPI laptops.

## Important design decisions
1. **async everywhere for I/O**: database and file operations are awaited, the UI thread is never blocked.
2. **Search debounce**: text boxes restart a 250 ms timer on every keystroke and query only when the user pauses.
3. **Safe deletes**: used exercises cannot be deleted (database rule + friendly message).
4. **Transactions**: saving a workout deletes old entries and inserts new ones inside one transaction.
5. **Global exception handler** in `Program.cs` as the last line of defence against crashes.

## Typical flow: saving a workout
`WorkoutsForm` (Add click) -> `WorkoutEditForm` (user fills data, Save click) -> `Validator` checks -> `WorkoutService.SaveAsync` (transaction) -> dialog returns `OK` -> `WorkoutsForm.ReloadAsync()` refreshes the grid.
