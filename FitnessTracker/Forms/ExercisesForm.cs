using FitnessTracker.Data;
using FitnessTracker.Helpers;
using FitnessTracker.Models;
using FitnessTracker.Services;

namespace FitnessTracker.Forms;

/// <summary>
/// Page: list, search, filter, add, edit and delete exercises.
/// The layout (controls, sizes, colors) is in ExercisesForm.Designer.cs and can be edited
/// visually in Visual Studio. This file contains only the behaviour (event handlers).
/// </summary>
public partial class ExercisesForm : BaseForm
{
    private readonly ExerciseService _service = new();
    private readonly SortableGrid<Exercise> _sortable;
    private bool _ready;   // becomes true on Load, so filters do not fire while the form is being built

    public ExercisesForm()
    {
        InitializeComponent();

        Theme.StyleGrid(gridExercises);
        _sortable = new SortableGrid<Exercise>(gridExercises);

        cmbMuscle.Items.Add("All muscle groups");
        cmbMuscle.Items.AddRange(DbInitializer.MuscleGroups);
        cmbMuscle.SelectedIndex = 0;
    }

    // ---------- events ----------

    private async void ExercisesForm_Load(object? sender, EventArgs e)
    {
        _ready = true;
        await ReloadAsync();
    }

    private async void btnAdd_Click(object? sender, EventArgs e) => await AddAsync();
    private async void btnEdit_Click(object? sender, EventArgs e) => await EditAsync();
    private async void btnDelete_Click(object? sender, EventArgs e) => await DeleteAsync();

    private async void gridExercises_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) await EditAsync();
    }

    private async void cmbMuscle_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_ready) await ReloadAsync();
    }

    /// <summary>Restart the 250 ms timer on every keystroke; the search runs when the user pauses typing.</summary>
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

    // ---------- logic ----------

    private async Task ReloadAsync()
    {
        try
        {
            string? group = cmbMuscle.SelectedIndex > 0 ? cmbMuscle.SelectedItem?.ToString() : null;
            var list = await _service.GetAllAsync(txtSearch.Text, group);
            _sortable.Bind(list);
            lblCount.Text = $"{list.Count} exercise(s)";
        }
        catch (Exception ex) { Msg.Failure("loading exercises", ex); }
    }

    private async Task AddAsync()
    {
        using var dlg = new ExerciseEditForm(null);
        if (dlg.ShowDialog(this) == DialogResult.OK) await ReloadAsync();
    }

    private async Task EditAsync()
    {
        var selected = _sortable.Selected;
        if (selected == null) { Msg.Info("Please select an exercise first."); return; }
        using var dlg = new ExerciseEditForm(selected);
        if (dlg.ShowDialog(this) == DialogResult.OK) await ReloadAsync();
    }

    private async Task DeleteAsync()
    {
        var selected = _sortable.Selected;
        if (selected == null) { Msg.Info("Please select an exercise first."); return; }
        if (!Msg.Confirm($"Delete the exercise \"{selected.Name}\"?")) return;

        try
        {
            await _service.DeleteAsync(selected.Id);
            await ReloadAsync();
        }
        catch (InvalidOperationException ex) { Msg.Warn(ex.Message); }
        catch (Exception ex) { Msg.Failure("deleting the exercise", ex); }
    }
}
