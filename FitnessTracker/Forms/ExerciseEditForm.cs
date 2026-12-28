using FitnessTracker.Data;
using FitnessTracker.Helpers;
using FitnessTracker.Models;
using FitnessTracker.Services;

namespace FitnessTracker.Forms;

/// <summary>
/// Dialog to add a new exercise or edit an existing one, with validation.
/// The layout is in ExerciseEditForm.Designer.cs (editable visually); this file holds the logic.
/// </summary>
public partial class ExerciseEditForm : BaseForm
{
    private readonly ExerciseService _service = new();
    private readonly Exercise? _existing;

    public ExerciseEditForm(Exercise? existing)
    {
        _existing = existing;
        InitializeComponent();

        Text = existing == null ? "Add exercise" : "Edit exercise";
        cmbMuscle.Items.AddRange(DbInitializer.MuscleGroups);

        if (existing != null)
        {
            txtName.Text = existing.Name;
            cmbMuscle.SelectedItem = existing.MuscleGroup;
            txtEquipment.Text = existing.Equipment;
        }
        else cmbMuscle.SelectedIndex = 0;
    }

    private async void btnSave_Click(object? sender, EventArgs e) => await SaveAsync();

    private async Task SaveAsync()
    {
        var error = Validator.ExerciseName(txtName.Text)
                    ?? Validator.Required(cmbMuscle.SelectedItem?.ToString(), "muscle group");
        if (error != null) { Msg.Warn(error); return; }

        try
        {
            btnSave.Enabled = false;
            if (await _service.NameExistsAsync(txtName.Text, _existing?.Id ?? 0))
            {
                Msg.Warn($"An exercise named \"{txtName.Text.Trim()}\" already exists.");
                return;
            }

            var ex = _existing ?? new Exercise();
            ex.Name = txtName.Text.Trim();
            ex.MuscleGroup = cmbMuscle.SelectedItem!.ToString()!;
            ex.Equipment = txtEquipment.Text.Trim();

            if (_existing == null) await _service.AddAsync(ex);
            else await _service.UpdateAsync(ex);

            DialogResult = DialogResult.OK;
        }
        catch (Exception ex) { Msg.Failure("saving the exercise", ex); }
        finally { btnSave.Enabled = true; }
    }
}
