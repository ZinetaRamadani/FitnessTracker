using FitnessTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Data;

/// <summary>EF Core context. The SQLite file lives in %LocalAppData%\FitnessTracker\fitness.db.</summary>
public class FitnessDbContext : DbContext
{
    public DbSet<Exercise> Exercises => Set<Exercise>();
    public DbSet<WorkoutSession> Sessions => Set<WorkoutSession>();
    public DbSet<SessionExercise> SessionExercises => Set<SessionExercise>();
    public DbSet<BodyMetric> BodyMetrics => Set<BodyMetric>();

    /// <summary>Optional override (used by automated tests): set the FITNESS_DB_PATH environment variable.</summary>
    public static string DbPath =>
        Environment.GetEnvironmentVariable("FITNESS_DB_PATH") is { Length: > 0 } custom
            ? custom
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "FitnessTracker", "fitness.db");

    public static string DbFolder => Path.GetDirectoryName(DbPath)!;

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        Directory.CreateDirectory(DbFolder);
        options.UseSqlite($"Data Source={DbPath}");
    }

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Exercise>(e =>
        {
            e.Property(x => x.Name).IsRequired().HasMaxLength(80);
            e.HasIndex(x => x.Name).IsUnique();
        });

        b.Entity<SessionExercise>(e =>
        {
            e.HasOne(x => x.Session).WithMany(s => s.Entries)
                .HasForeignKey(x => x.SessionId).OnDelete(DeleteBehavior.Cascade);

            // An exercise that is used in a session cannot be deleted by accident.
            e.HasOne(x => x.Exercise).WithMany(x => x.Entries)
                .HasForeignKey(x => x.ExerciseId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
