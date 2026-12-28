using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessTracker.Models;

/// <summary>
/// Join entity: an exercise performed inside a session (sets x reps x weight).
/// This is the many-to-many link between <see cref="WorkoutSession"/> and <see cref="Exercise"/>.
/// </summary>
public class SessionExercise
{
    public int Id { get; set; }

    public int SessionId { get; set; }
    public WorkoutSession? Session { get; set; }

    public int ExerciseId { get; set; }
    public Exercise? Exercise { get; set; }

    public int Sets { get; set; }
    public int Reps { get; set; }
    public double WeightKg { get; set; }

    /// <summary>Total volume = sets x reps x weight.</summary>
    [NotMapped]
    public double Volume => Sets * Reps * WeightKg;
}
