using FitnessTracker.Helpers;
using FitnessTracker.Services;
using ScottPlot.WinForms;

namespace FitnessTracker.Forms;

/// <summary>
/// Home page: key numbers, weekly volume chart and latest personal records.
/// Layout: DashboardForm.Designer.cs (visual). Behaviour: this file.
/// The chart control is created in code and placed inside the empty panel "pnlChartCard".
/// </summary>
public partial class DashboardForm : BaseForm
{
    private readonly StatsService _stats = new();
    private readonly FormsPlot _plot = new() { Dock = DockStyle.Fill };

    public DashboardForm()
    {
        InitializeComponent();
        pnlChartCard.Controls.Add(_plot);
    }

    private async void DashboardForm_Load(object? sender, EventArgs e) => await LoadAsync();

    private async Task LoadAsync()
    {
        try
        {
            var d = await _stats.GetDashboardAsync();
            lblWeek.Text = d.SessionsThisWeek.ToString();
            lblTotal.Text = d.TotalSessions.ToString();
            lblVolume.Text = d.TotalVolume.ToString("N0");
            lblStreak.Text = d.StreakWeeks.ToString();
            lblTop.Text = d.TopExercise;

            listPrs.Items.Clear();
            foreach (var pr in d.RecentPersonalRecords)
                listPrs.Items.Add(new ListViewItem(new[] { pr.Exercise, pr.WeightKg.ToString("0.##"), pr.Date.ToString("dd MMM yyyy") }));
            if (d.RecentPersonalRecords.Count == 0)
                listPrs.Items.Add(new ListViewItem(new[] { "No records yet", "", "" }));

            DrawWeeklyChart(d.Weekly);
        }
        catch (Exception ex) { Msg.Failure("loading the dashboard", ex); }
    }

    private void DrawWeeklyChart(List<WeeklyVolume> weekly)
    {
        var plt = _plot.Plot;
        plt.Clear();
        plt.Title("Training volume per week (kg)");

        var values = weekly.Select(w => w.Volume).ToArray();
        var bars = plt.Add.Bars(values);
        bars.Color = ScottPlot.Color.FromHex("#2563EB");

        var ticks = weekly.Select((w, i) => new ScottPlot.Tick(i, w.WeekStart.ToString("dd MMM"))).ToArray();
        plt.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.NumericManual(ticks);
        plt.Axes.Margins(bottom: 0, top: 0.15);
        _plot.Refresh();
    }
}
