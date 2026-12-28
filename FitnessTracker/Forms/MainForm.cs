using FitnessTracker.Helpers;

namespace FitnessTracker.Forms;

/// <summary>
/// Main window: a navigation sidebar on the left and the current page on the right.
/// Layout: MainForm.Designer.cs (visual). Behaviour: this file.
/// Pages are borderless child forms that are created when the user navigates to them.
/// </summary>
public partial class MainForm : BaseForm
{
    private Form? _current;
    private Button? _active;

    public MainForm()
    {
        InitializeComponent();
    }

    private void MainForm_Load(object? sender, EventArgs e) => Navigate(btnDashboard, () => new DashboardForm());

    // One click handler per navigation button: each opens its own page.
    private void btnDashboard_Click(object? sender, EventArgs e) => Navigate(btnDashboard, () => new DashboardForm());
    private void btnExercises_Click(object? sender, EventArgs e) => Navigate(btnExercises, () => new ExercisesForm());
    private void btnWorkouts_Click(object? sender, EventArgs e) => Navigate(btnWorkouts, () => new WorkoutsForm());
    private void btnProgress_Click(object? sender, EventArgs e) => Navigate(btnProgress, () => new ProgressForm());
    private void btnReports_Click(object? sender, EventArgs e) => Navigate(btnReports, () => new ReportsForm());
    private void btnAbout_Click(object? sender, EventArgs e) => Navigate(btnAbout, () => new AboutForm());

    /// <summary>Replaces the current page with a new one and highlights the clicked button.</summary>
    private void Navigate(Button button, Func<Form> createPage)
    {
        try
        {
            var page = createPage();

            pnlContent.SuspendLayout();
            if (_current != null)
            {
                pnlContent.Controls.Remove(_current);
                _current.Dispose();
            }
            _current = page;
            Theme.MakePage(page);
            pnlContent.Controls.Add(page);
            page.Show();
            pnlContent.ResumeLayout();

            if (_active != null) _active.BackColor = Theme.Sidebar;
            _active = button;
            button.BackColor = Theme.Primary;
        }
        catch (Exception ex)
        {
            Msg.Failure("opening this page", ex);
        }
    }
}
