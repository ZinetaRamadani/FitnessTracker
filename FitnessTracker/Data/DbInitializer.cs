using FitnessTracker.Models;

namespace FitnessTracker.Data;

public static class DbInitializer
{
    public static readonly string[] MuscleGroups =
    {
        "Chest", "Back", "Legs", "Shoulders", "Arms", "Core", "Cardio", "Full Body"
    };

    /// <summary>Creates the database if needed and seeds a few common exercises on first run.</summary>
    public static void Initialize()
    {
        using var db = new FitnessDbContext();
        db.Database.EnsureCreated();

        if (db.Exercises.Any()) return;

        db.Exercises.AddRange(
            new Exercise { Name = "Bench Press", MuscleGroup = "Chest", Equipment = "Barbell" },
            new Exercise { Name = "Incline Dumbbell Press", MuscleGroup = "Chest", Equipment = "Dumbbell" },
            new Exercise { Name = "Pull-Up", MuscleGroup = "Back", Equipment = "Bodyweight" },
            new Exercise { Name = "Barbell Row", MuscleGroup = "Back", Equipment = "Barbell" },
            new Exercise { Name = "Squat", MuscleGroup = "Legs", Equipment = "Barbell" },
            new Exercise { Name = "Deadlift", MuscleGroup = "Back", Equipment = "Barbell" },
            new Exercise { Name = "Overhead Press", MuscleGroup = "Shoulders", Equipment = "Barbell" },
            new Exercise { Name = "Bicep Curl", MuscleGroup = "Arms", Equipment = "Dumbbell" },
            new Exercise { Name = "Plank", MuscleGroup = "Core", Equipment = "Bodyweight" },
            new Exercise { Name = "Running", MuscleGroup = "Cardio", Equipment = "None" });
        db.SaveChanges();
    }
}
