using FitnessTracker.Helpers;
using FitnessTracker.Models;
using FitnessTracker.Services;
using ScottPlot.WinForms;

namespace FitnessTracker.Forms;

/// <summary>
/// Page with two tabs: progress per exercise, and body weight tracking.
/// Layout: ProgressForm.Designer.cs (visual). Behaviour: this file.
/// The two chart controls are created in code and placed inside the empty panels
/// "pnlExerciseChart" and "pnlBodyChart".
/// </summary>
public partial class ProgressForm : BaseForm
{
    private readonly ExerciseService _exercises = new();
    private readonly StatsService _stats = new();
    private readonly WorkoutService _workouts = new();

    private readonly FormsPlot _exercisePlot = new() { Dock = DockStyle.Fill };
    private readonly FormsPlot _bodyPlot = new() { Dock = DockStyle.Fill };
    private List<BodyMetric> _metrics = new();

    public ProgressForm()
    {
        InitializeComponent();
        dtpMetricDate.MaxDate = DateTime.Today;
        pnlExerciseChart.Controls.Add(_exercisePlot);
        pnlBodyChart.Controls.Add(_bodyPlot);
    }

    // ---------- events ----------

    private async void ProgressForm_Load(object? sender, EventArgs e)
    {
        cmbMetric.SelectedIndex = 1; // default: "Total volume (kg)" (matches what is drawn first)
        await LoadExercisesAsync();
        await LoadMetricsAsync();
    }

    private async void cmbExercise_SelectedIndexChanged(object? sender, EventArgs e) => await DrawExerciseAsync();
    private async void cmbMetric_SelectedIndexChanged(object? sender, EventArgs e) => await DrawExerciseAsync();
    private async void btnAddMetric_Click(object? sender, EventArgs e) => await AddMetricAsync();
    private async void btnDeleteMetric_Click(object? sender, EventArgs e) => await DeleteMetricAsync();

    // ---------- Exercise progress ----------

    private async Task LoadExercisesAsync()
    {
        try
        {
            var list = await _exercises.GetAllAsync();
            // Pre-select the exercise with the most training volume, so the chart is not empty.
            var top = (await _stats.GetExerciseSummariesAsync()).FirstOrDefault();
            cmbExercise.DataSource = list;
            cmbExercise.DisplayMember = nameof(Exercise.Name);
            if (top != null)
            {
                var match = list.FirstOrDefault(e => e.Name == top.Exercise);
                if (match != null) cmbExercise.SelectedItem = match;
            }
            if (list.Count == 0) DrawEmpty(_exercisePlot, "No exercises yet");
        }
        catch (Exception ex) { Msg.Failure("loading exercises", ex); }
    }

    private async Task DrawExerciseAsync()
    {
        if (cmbExercise.SelectedItem is not Exercise ex) return;
        try
        {
            var points = await _stats.GetExerciseProgressAsync(ex.Id);
            if (points.Count == 0)
            {
                lblPr.Text = "";
                DrawEmpty(_exercisePlot, $"No workouts recorded for {ex.Name} yet");
                return;
            }

            bool useWeight = cmbMetric.SelectedIndex == 0;
            var xs = points.Select(p => p.Date.ToOADate()).ToArray();
            var ys = points.Select(p => useWeight ? p.MaxWeightKg : p.Volume).ToArray();

            var plt = _exercisePlot.Plot;
            plt.Clear();
            plt.Title($"{ex.Name} - {(useWeight ? "max weight per workout (kg)" : "total volume per workout (kg)")}");
            var line = plt.Add.Scatter(xs, ys);
            line.Color = ScottPlot.Color.FromHex("#2563EB");
            line.LineWidth = 2;
            line.MarkerSize = 8;
            plt.Axes.DateTimeTicksBottom();
            plt.Axes.AutoScale();
            _exercisePlot.Refresh();

            var best = points.OrderByDescending(p => p.MaxWeightKg).First();
            lblPr.Text = best.MaxWeightKg > 0
                ? $"   Personal record: {best.MaxWeightKg:0.##} kg ({best.Date:dd MMM yyyy})"
                : "";
        }
        catch (Exception e) { Msg.Failure("drawing the chart", e); }
    }

    private static void DrawEmpty(FormsPlot control, string title)
    {
        control.Plot.Clear();
        control.Plot.Title(title);
        control.Refresh();
    }

    // ---------- Body weight ----------

    private async Task LoadMetricsAsync()
    {
        try
        {
            _metrics = await _workouts.GetMetricsAsync();
            listMetrics.DataSource = null;
            listMetrics.DataSource = _metrics.OrderByDescending(m => m.Date)
                .Select(m => new MetricItem(m)).ToList();

            if (_metrics.Count == 0) { DrawEmpty(_bodyPlot, "No body weight entries yet"); return; }

            var plt = _bodyPlot.Plot;
            plt.Clear();
            plt.Title("Body weight (kg)");
            var line = plt.Add.Scatter(_metrics.Select(m => m.Date.ToOADate()).ToArray(),
                                       _metrics.Select(m => m.WeightKg).ToArray());
            line.Color = ScottPlot.Color.FromHex("#16A34A");
            line.LineWidth = 2;
            line.MarkerSize = 8;
            plt.Axes.DateTimeTicksBottom();
            plt.Axes.AutoScale();
            _bodyPlot.Refresh();
        }
        catch (Exception ex) { Msg.Failure("loading body weight data", ex); }
    }

    private async Task AddMetricAsync()
    {
        var error = Validator.BodyWeight((double)nudMetricWeight.Value);
        if (error != null) { Msg.Warn(error); return; }
        try
        {
            await _workouts.AddMetricAsync(new BodyMetric
            {
                Date = dtpMetricDate.Value.Date,
                WeightKg = (double)nudMetricWeight.Value
            });
            await LoadMetricsAsync();
        }
        catch (Exception ex) { Msg.Failure("saving the measurement", ex); }
    }

    private async Task DeleteMetricAsync()
    {
        if (listMetrics.SelectedItem is not MetricItem item) { Msg.Info("Please select an entry first."); return; }
        if (!Msg.Confirm("Delete the selected measurement?")) return;
        try
        {
            await _workouts.DeleteMetricAsync(item.Metric.Id);
            await LoadMetricsAsync();
        }
        catch (Exception ex) { Msg.Failure("deleting the measurement", ex); }
    }

    private sealed record MetricItem(BodyMetric Metric)
    {
        public override string ToString() => $"{Metric.Date:dd MMM yyyy}  -  {Metric.WeightKg:0.0} kg";
    }
}
