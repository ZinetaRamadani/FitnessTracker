using FitnessTracker.Data;
using FitnessTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Services;

/// <summary>CRUD + search for exercises.</summary>
public class ExerciseService
{
    public async Task<List<Exercise>> GetAllAsync(string? search = null, string? muscleGroup = null)
    {
        await using var db = new FitnessDbContext();
        IQueryable<Exercise> q = db.Exercises.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(muscleGroup))
            q = q.Where(e => e.MuscleGroup == muscleGroup);

        var list = await q.OrderBy(e => e.Name).ToListAsync();

        // Case-insensitive search done in memory (SQLite LIKE is only ASCII case-insensitive).
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            list = list.Where(e =>
                e.Name.Contains(s, StringComparison.CurrentCultureIgnoreCase) ||
                e.Equipment.Contains(s, StringComparison.CurrentCultureIgnoreCase)).ToList();
        }
        return list;
    }

    public async Task<bool> NameExistsAsync(string name, int excludeId = 0)
    {
        await using var db = new FitnessDbContext();
        var all = await db.Exercises.AsNoTracking()
            .Where(e => e.Id != excludeId).Select(e => e.Name).ToListAsync();
        return all.Any(n => string.Equals(n, name.Trim(), StringComparison.CurrentCultureIgnoreCase));
    }

    public async Task AddAsync(Exercise exercise)
    {
        await using var db = new FitnessDbContext();
        db.Exercises.Add(exercise);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Exercise exercise)
    {
        await using var db = new FitnessDbContext();
        db.Exercises.Update(exercise);
        await db.SaveChangesAsync();
    }

    /// <summary>Deletes an exercise. Throws <see cref="InvalidOperationException"/> if it is used in any session.</summary>
    public async Task DeleteAsync(int id)
    {
        await using var db = new FitnessDbContext();
        if (await db.SessionExercises.AnyAsync(se => se.ExerciseId == id))
            throw new InvalidOperationException(
                "This exercise is used in one or more workouts, so it cannot be deleted.");

        var entity = await db.Exercises.FindAsync(id);
        if (entity == null) return;
        db.Exercises.Remove(entity);
        await db.SaveChangesAsync();
    }

    /// <summary>Adds exercises whose names do not exist yet. Returns (added, skipped).</summary>
    public async Task<(int Added, int Skipped)> AddManyAsync(IEnumerable<Exercise> exercises)
    {
        await using var db = new FitnessDbContext();
        var existing = (await db.Exercises.Select(e => e.Name).ToListAsync())
            .ToHashSet(StringComparer.CurrentCultureIgnoreCase);

        int added = 0, skipped = 0;
        foreach (var ex in exercises)
        {
            var name = ex.Name?.Trim() ?? "";
            if (name.Length == 0 || name.Length > 80 || !existing.Add(name)) { skipped++; continue; }
            db.Exercises.Add(new Exercise
            {
                Name = name,
                MuscleGroup = ex.MuscleGroup?.Trim() ?? "",
                Equipment = ex.Equipment?.Trim() ?? ""
            });
            added++;
        }
        await db.SaveChangesAsync();
        return (added, skipped);
    }
}
