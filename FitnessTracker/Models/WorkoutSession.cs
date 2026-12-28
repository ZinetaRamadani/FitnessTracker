namespace FitnessTracker.Models;

/// <summary>One training session on a given day. Contains many <see cref="SessionExercise"/> entries.</summary>
public class WorkoutSession
{
    public int Id { get; set; }
    public DateTime Date { get; set; } = DateTime.Today;
    public int DurationMinutes { get; set; }
    public string Notes { get; set; } = string.Empty;

    public List<SessionExercise> Entries { get; set; } = new();
}
