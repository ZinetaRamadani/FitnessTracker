namespace FitnessTracker.Forms;

/// <summary>Display row for the entries grid inside the workout editor.</summary>
public class EntryRow
{
    public int ExerciseId { get; set; }
    public string Exercise { get; set; } = "";
    public int Sets { get; set; }
    public int Reps { get; set; }
    public double WeightKg { get; set; }
    public double Volume => Sets * Reps * WeightKg;
}
