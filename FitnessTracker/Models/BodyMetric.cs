namespace FitnessTracker.Models;

/// <summary>A body weight measurement on a given date.</summary>
public class BodyMetric
{
    public int Id { get; set; }
    public DateTime Date { get; set; } = DateTime.Today;
    public double WeightKg { get; set; }
}
