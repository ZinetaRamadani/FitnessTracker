namespace FitnessTracker.Forms;

/// <summary>Display row for the workouts grid.</summary>
public class SessionRow
{
    public int Id { get; init; }
    public DateTime Date { get; init; }
    public int DurationMinutes { get; init; }
    public int ExerciseCount { get; init; }
    public string Exercises { get; init; } = "";
    public double TotalVolume { get; init; }
    public string Notes { get; init; } = "";
}
