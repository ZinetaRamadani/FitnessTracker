namespace FitnessTracker.Models;

/// <summary>An exercise definition, e.g. "Bench Press" (chest).</summary>
public class Exercise
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string MuscleGroup { get; set; } = string.Empty;
    public string Equipment { get; set; } = string.Empty;

    public List<SessionExercise> Entries { get; set; } = new();

    public override string ToString() => Name;
}
