using System.ComponentModel;
using FitnessTracker.Helpers;
using FitnessTracker.Models;
using FitnessTracker.Services;

namespace FitnessTracker.Forms;

/// <summary>
/// Master-detail dialog: workout details on top (date, duration, notes),
/// the exercises performed in this workout below (sets x reps x weight).
/// Layout: WorkoutEditForm.Designer.cs (visual). Behaviour: this file.
/// </summary>
public partial class WorkoutEditForm : BaseForm
{
    private readonly WorkoutService _service = new();
    private readonly WorkoutSession? _existing;
    private readonly BindingList<EntryRow> _entries = new();
    private EntryRow? _editing;   // row currently being edited via double-click (null = adding)

    public WorkoutEditForm(WorkoutSession? existing, List<Exercise> exercises)
    {
        _existing = existing;
        InitializeComponent();

        Text = existing == null ? "Add workout" : "Edit workout";
        dtpDate.MaxDate = DateTime.Today;           // a workout cannot be in the future

        cmbExercise.DataSource = exercises;
        cmbExercise.DisplayMember = nameof(Exercise.Name);

        Theme.StyleGrid(gridEntries);
        gridEntries.DataSource = _entries;
        gridEntries.CellDoubleClick += gridEntries_CellDoubleClick;
        _entries.ListChanged += (_, _) => UpdateTotal();

        if (existing != null)
        {
            dtpDate.Value = existing.Date.Date > DateTime.Today ? DateTime.Today : existing.Date.Date;
            nudDuration.Value = Math.Clamp(existing.DurationMinutes, 0, 600);
            txtNotes.Text = existing.Notes;
            foreach (var e in existing.Entries)
                _entries.Add(new EntryRow
                {
                    ExerciseId = e.ExerciseId, Exercise = e.Exercise?.Name ?? "?",
                    Sets = e.Sets, Reps = e.Reps, WeightKg = e.WeightKg
                });
        }
        UpdateTotal();
    }

    private void UpdateTotal() =>
        lblTotal.Text = $"{_entries.Count} exercise(s), volume: {_entries.Sum(e => e.Volume):N0} kg   ";

    // ---------- events ----------

    private void btnAddEntry_Click(object? sender, EventArgs e)
    {
        if (cmbExercise.SelectedItem is not Exercise ex) { Msg.Warn("Please choose an exercise."); return; }

        var error = Validator.Sets((int)nudSets.Value)
                    ?? Validator.Reps((int)nudReps.Value)
                    ?? Validator.Weight((double)nudWeight.Value);
        if (error != null) { Msg.Warn(error); return; }

        if (_editing != null)
        {
            // "Update" mode: overwrite the row that was double-clicked.
            _editing.ExerciseId = ex.Id;
            _editing.Exercise = ex.Name;
            _editing.Sets = (int)nudSets.Value;
            _editing.Reps = (int)nudReps.Value;
            _editing.WeightKg = (double)nudWeight.Value;
            _entries.ResetItem(_entries.IndexOf(_editing));
            StopEditing();
            return;
        }

        _entries.Add(new EntryRow
        {
            ExerciseId = ex.Id, Exercise = ex.Name,
            Sets = (int)nudSets.Value, Reps = (int)nudReps.Value, WeightKg = (double)nudWeight.Value
        });
    }

    // Double-click a row: load it into the input boxes and switch the button to "Update".
    private void gridEntries_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || gridEntries.Rows[e.RowIndex].DataBoundItem is not EntryRow row) return;
        _editing = row;
        var match = cmbExercise.Items.Cast<Exercise>().FirstOrDefault(x => x.Id == row.ExerciseId);
        if (match != null) cmbExercise.SelectedItem = match;
        nudSets.Value = Math.Clamp(row.Sets, (int)nudSets.Minimum, (int)nudSets.Maximum);
        nudReps.Value = Math.Clamp(row.Reps, (int)nudReps.Minimum, (int)nudReps.Maximum);
        nudWeight.Value = Math.Clamp((decimal)row.WeightKg, nudWeight.Minimum, nudWeight.Maximum);
        btnAddEntry.Text = "Update";
    }

    private void StopEditing()
    {
        _editing = null;
        btnAddEntry.Text = "Add exercise";
    }

    private void btnRemoveEntry_Click(object? sender, EventArgs e)
    {
        if (gridEntries.CurrentRow?.DataBoundItem is EntryRow row)
        {
            if (row == _editing) StopEditing();
            _entries.Remove(row);
        }
        else Msg.Info("Please select a row to remove.");
    }

    private async void btnSave_Click(object? sender, EventArgs e) => await SaveAsync();

    private async Task SaveAsync()
    {
        var error = Validator.WorkoutDate(dtpDate.Value) ?? Validator.Duration((int)nudDuration.Value);
        if (error != null) { Msg.Warn(error); return; }
        if (_entries.Count == 0) { Msg.Warn("Add at least one exercise to this workout."); return; }

        try
        {
            btnSave.Enabled = false;
            var session = new WorkoutSession
            {
                Id = _existing?.Id ?? 0,
                Date = dtpDate.Value.Date,
                DurationMinutes = (int)nudDuration.Value,
                Notes = txtNotes.Text.Trim(),
                Entries = _entries.Select(x => new SessionExercise
                {
                    ExerciseId = x.ExerciseId, Sets = x.Sets, Reps = x.Reps, WeightKg = x.WeightKg
                }).ToList()
            };
            await _service.SaveAsync(session);
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex) { Msg.Failure("saving the workout", ex); }
        finally { btnSave.Enabled = true; }
    }
}
