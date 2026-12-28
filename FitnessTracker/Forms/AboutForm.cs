using FitnessTracker.Data;
using FitnessTracker.Helpers;

namespace FitnessTracker.Forms;

/// <summary>Help and About page. Layout: AboutForm.Designer.cs. Text and heading styling: this file.</summary>
public partial class AboutForm : BaseForm
{
    private static readonly string[] Headings = { "ABOUT", "HOW TO USE", "TIPS", "YOUR DATA" };

    public AboutForm()
    {
        InitializeComponent();

        rtbAbout.Text =
            "ABOUT\n" +
            "Fitness Tracker - Visual Programming project (Windows Forms, C#, .NET 10, SQLite + EF Core).\n" +
            "Track your workouts, follow your progress and see statistics about your training.\n\n" +
            "HOW TO USE\n" +
            "1. Exercises - manage your list of exercises. Search by name, filter by muscle group, click a column header to sort. Double-click a row to edit it.\n" +
            "2. Workouts - add a workout: choose the date, then add exercises with sets, reps and weight. Edit or delete workouts later. Filter by date or search by exercise.\n" +
            "3. Progress - choose an exercise to see a chart of your max weight or volume over time. The second tab tracks your body weight.\n" +
            "4. Reports - statistics per exercise for the last 7/30/90 days or all time. Export workouts or exercises to CSV/JSON, and import exercises from a file.\n" +
            "5. Dashboard - quick overview: workouts this week, total volume, week streak, weekly volume chart and your personal records.\n\n" +
            "TIPS\n" +
            "- Volume = sets x reps x weight.\n" +
            "- A personal record (PR) is the heaviest weight you have ever lifted for an exercise.\n" +
            "- An exercise that is used in a workout cannot be deleted.\n" +
            "- The import file (CSV) needs the columns: Name, MuscleGroup, Equipment.\n\n" +
            "YOUR DATA\n" +
            "Everything is stored locally in this file:\n" + FitnessDbContext.DbPath + "\n";
    }

    private void AboutForm_Load(object? sender, EventArgs e)
    {
        // Colored, bigger section headings.
        foreach (var heading in Headings)
        {
            int i = rtbAbout.Text.IndexOf(heading, StringComparison.Ordinal);
            if (i < 0) continue;
            rtbAbout.Select(i, heading.Length);
            rtbAbout.SelectionFont = new Font("Segoe UI Semibold", 12f);
            rtbAbout.SelectionColor = Theme.Primary;
        }
        rtbAbout.Select(0, 0);
    }
}
