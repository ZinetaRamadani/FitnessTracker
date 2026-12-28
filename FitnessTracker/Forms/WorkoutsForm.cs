using FitnessTracker.Helpers;
using FitnessTracker.Models;
using FitnessTracker.Services;

namespace FitnessTracker.Forms;

/// <summary>
/// Page: list and filter workouts, add/edit/delete a workout.
/// Layout: WorkoutsForm.Designer.cs (visual). Behaviour: this file.
/// </summary>
public partial class WorkoutsForm : BaseForm
{
    private readonly WorkoutService _workouts = new();
    private readonly ExerciseService _exercises = new();
    private readonly SortableGrid<SessionRow> _sortable;
    private bool _ready;

    public WorkoutsForm()
    {
        InitializeComponent();
        Theme.StyleGrid(gridWorkouts);
        _sortable = new SortableGrid<SessionRow>(gridWorkouts);
    }

    // ---------- events ----------

    private async void WorkoutsForm_Load(object? sender, EventArgs e)
    {
        _ready = true;
        await ReloadAsync();
    }

    private async void btnAdd_Click(object? sender, EventArgs e) => await OpenEditorAsync(null);
    private async void btnEdit_Click(object? sender, EventArgs e) => await EditSelectedAsync();
    private async void btnDelete_Click(object? sender, EventArgs e) => await DeleteSelectedAsync();

    private async void gridWorkouts_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) await EditSelectedAsync();
    }

    private void txtSearch_TextChanged(object? sender, EventArgs e)
    {
        if (!_ready) return;
        tmrSearch.Stop();
        tmrSearch.Start();
    }

    private async void tmrSearch_Tick(object? sender, EventArgs e)
    {
        tmrSearch.Stop();
        await ReloadAsync();
    }

    private async void dtpFrom_ValueChanged(object? sender, EventArgs e)
    {
        if (_ready) await ReloadAsync();
    }

    private async void dtpTo_ValueChanged(object? sender, EventArgs e)
    {
        if (_ready) await ReloadAsync();
    }

    private async void btnClear_Click(object? sender, EventArgs e)
    {
        txtSearch.Clear();
        dtpFrom.Checked = false;
        dtpTo.Checked = false;
        await ReloadAsync();
    }

    // ---------- logic ----------

    private async Task ReloadAsync()
    {
        try
        {
            DateTime? from = dtpFrom.Checked ? dtpFrom.Value : null;
            DateTime? to = dtpTo.Checked ? dtpTo.Value : null;
            if (from.HasValue && to.HasValue && from > to)
            {
                Msg.Warn("The \"From\" date must be before the \"To\" date.");
                return;
            }

            var sessions = await _workouts.GetSessionsAsync(from, to, txtSearch.Text);
            var rows = sessions.Select(s => new SessionRow
            {
                Id = s.Id,
                Date = s.Date,
                DurationMinutes = s.DurationMinutes,
                ExerciseCount = s.Entries.Count,
                Exercises = string.Join(", ", s.Entries.Select(e => e.Exercise?.Name).Where(n => n != null).Distinct()),
                TotalVolume = s.Entries.Sum(e => e.Volume),
                Notes = s.Notes
            }).ToList();

            _sortable.Bind(rows);
            lblCount.Text = $"{rows.Count} workout(s)";
        }
        catch (Exception ex) { Msg.Failure("loading workouts", ex); }
    }

    private async Task EditSelectedAsync()
    {
        var row = _sortable.Selected;
        if (row == null) { Msg.Info("Please select a workout first."); return; }
        await OpenEditorAsync(row.Id);
    }

    private async Task OpenEditorAsync(int? sessionId)
    {
        try
        {
            var allExercises = await _exercises.GetAllAsync();
            if (allExercises.Count == 0)
            {
                Msg.Warn("Please add at least one exercise first (page \"Exercises\").");
                return;
            }

            WorkoutSession? session = null;
            if (sessionId.HasValue)
            {
                session = await _workouts.GetByIdAsync(sessionId.Value);
                if (session == null) { Msg.Warn("This workout no longer exists."); await ReloadAsync(); return; }
            }

            using var dlg = new WorkoutEditForm(session, allExercises);
            if (dlg.ShowDialog(this) == DialogResult.OK) await ReloadAsync();
        }
        catch (Exception ex) { Msg.Failure("opening the workout", ex); }
    }

    private async Task DeleteSelectedAsync()
    {
        var row = _sortable.Selected;
        if (row == null) { Msg.Info("Please select a workout first."); return; }
        if (!Msg.Confirm($"Delete the workout from {row.Date:dd MMM yyyy}?")) return;

        try
        {
            await _workouts.DeleteAsync(row.Id);
            await ReloadAsync();
        }
        catch (Exception ex) { Msg.Failure("deleting the workout", ex); }
    }
}
