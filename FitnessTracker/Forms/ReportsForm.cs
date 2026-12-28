using FitnessTracker.Helpers;
using FitnessTracker.Services;

namespace FitnessTracker.Forms;

/// <summary>
/// Page: per-exercise statistics for a period, plus CSV/JSON export and import.
/// Layout: ReportsForm.Designer.cs (visual). Behaviour: this file.
/// </summary>
public partial class ReportsForm : BaseForm
{
    private readonly StatsService _stats = new();
    private readonly WorkoutService _workouts = new();
    private readonly ExerciseService _exercises = new();
    private readonly ExportService _export = new();
    private readonly SortableGrid<ExerciseSummary> _sortable;
    private bool _ready;

    public ReportsForm()
    {
        InitializeComponent();
        Theme.StyleGrid(gridReport);
        _sortable = new SortableGrid<ExerciseSummary>(gridReport);
        cmbPeriod.SelectedIndex = 1;   // "Last 30 days"
    }

    // ---------- events ----------

    private async void ReportsForm_Load(object? sender, EventArgs e)
    {
        _ready = true;
        await LoadAsync();
    }

    private async void cmbPeriod_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_ready) await LoadAsync();
    }

    private async void btnExportWorkouts_Click(object? sender, EventArgs e) => await ExportWorkoutsAsync();
    private async void btnExportExercises_Click(object? sender, EventArgs e) => await ExportExercisesAsync();
    private async void btnImportExercises_Click(object? sender, EventArgs e) => await ImportExercisesAsync();

    // ---------- logic ----------

    private DateTime? PeriodStart() => cmbPeriod.SelectedIndex switch
    {
        0 => DateTime.Today.AddDays(-6),
        1 => DateTime.Today.AddDays(-29),
        2 => DateTime.Today.AddDays(-89),
        _ => null
    };

    private async Task LoadAsync()
    {
        try
        {
            var list = await _stats.GetExerciseSummariesAsync(PeriodStart());
            _sortable.Bind(list);
            lblSummary.Text = list.Count == 0
                ? "   No workouts in this period."
                : $"   {list.Count} exercise(s), total volume {list.Sum(s => s.TotalVolume):N0} kg";
        }
        catch (Exception ex) { Msg.Failure("building the report", ex); }
    }

    private static string? AskSavePath(string title, string baseName)
    {
        using var dlg = new SaveFileDialog
        {
            Title = title,
            FileName = baseName,
            Filter = "CSV file (*.csv)|*.csv|JSON file (*.json)|*.json",
            AddExtension = true
        };
        return dlg.ShowDialog() == DialogResult.OK ? dlg.FileName : null;
    }

    private async Task ExportWorkoutsAsync()
    {
        var path = AskSavePath("Export workouts", $"workouts-{DateTime.Today:yyyyMMdd}");
        if (path == null) return;
        try
        {
            var sessions = await _workouts.GetSessionsAsync();
            await _export.ExportSessionsAsync(sessions, path);
            Msg.Info($"Exported {sessions.Count} workout(s) to:\n{path}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Msg.Error("The file could not be written. Check that it is not open in another program and that you can write to this folder.\n\n" + ex.Message);
        }
        catch (Exception ex) { Msg.Failure("exporting workouts", ex); }
    }

    private async Task ExportExercisesAsync()
    {
        var path = AskSavePath("Export exercises", "exercises");
        if (path == null) return;
        try
        {
            var list = await _exercises.GetAllAsync();
            await _export.ExportExercisesAsync(list, path);
            Msg.Info($"Exported {list.Count} exercise(s) to:\n{path}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Msg.Error("The file could not be written. Check that it is not open in another program and that you can write to this folder.\n\n" + ex.Message);
        }
        catch (Exception ex) { Msg.Failure("exporting exercises", ex); }
    }

    private async Task ImportExercisesAsync()
    {
        using var dlg = new OpenFileDialog
        {
            Title = "Import exercises",
            Filter = "CSV or JSON (*.csv;*.json)|*.csv;*.json"
        };
        if (dlg.ShowDialog() != DialogResult.OK) return;

        try
        {
            var items = await _export.ReadExercisesAsync(dlg.FileName);
            if (items.Count == 0) { Msg.Warn("The file does not contain any exercises."); return; }

            var (added, skipped) = await _exercises.AddManyAsync(items);
            Msg.Info($"Import finished.\n\nAdded: {added}\nSkipped (duplicates or invalid): {skipped}");
        }
        catch (FormatException ex) { Msg.Warn(ex.Message); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Msg.Error("The file could not be read.\n\n" + ex.Message);
        }
        catch (Exception ex) { Msg.Failure("importing exercises", ex); }
    }
}
