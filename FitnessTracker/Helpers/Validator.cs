namespace FitnessTracker.Helpers;

/// <summary>Input validation rules. Each method returns an error message, or null when the input is valid.</summary>
public static class Validator
{
    public static string? ExerciseName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name)) return "Please enter the exercise name.";
        if (name.Trim().Length < 2) return "The exercise name must have at least 2 characters.";
        if (name.Trim().Length > 80) return "The exercise name can have at most 80 characters.";
        return null;
    }

    public static string? Required(string? value, string fieldName) =>
        string.IsNullOrWhiteSpace(value) ? $"Please choose or enter: {fieldName}." : null;

    public static string? WorkoutDate(DateTime date) =>
        date.Date > DateTime.Today ? "The workout date cannot be in the future." : null;

    public static string? Duration(int minutes) =>
        minutes is < 0 or > 600 ? "Duration must be between 0 and 600 minutes." : null;

    public static string? Sets(int sets) =>
        sets is < 1 or > 100 ? "Sets must be between 1 and 100." : null;

    public static string? Reps(int reps) =>
        reps is < 1 or > 1000 ? "Reps must be between 1 and 1000." : null;

    public static string? Weight(double kg) =>
        kg is < 0 or > 1000 ? "Weight must be between 0 and 1000 kg." : null;

    public static string? BodyWeight(double kg) =>
        kg is < 20 or > 400 ? "Body weight must be between 20 and 400 kg." : null;
}
