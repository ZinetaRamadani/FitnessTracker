using FitnessTracker.Data;
using FitnessTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Services;

/// <summary>CRUD for workout sessions (with their exercise entries) and body weight measurements.</summary>
public class WorkoutService
{
    public async Task<List<WorkoutSession>> GetSessionsAsync(DateTime? from = null, DateTime? to = null, string? exerciseSearch = null)
    {
        await using var db = new FitnessDbContext();
        IQueryable<WorkoutSession> q = db.Sessions.AsNoTracking()
            .Include(s => s.Entries).ThenInclude(e => e.Exercise);

        if (from.HasValue) q = q.Where(s => s.Date >= from.Value.Date);
        if (to.HasValue) q = q.Where(s => s.Date < to.Value.Date.AddDays(1));

        var list = await q.OrderByDescending(s => s.Date).ToListAsync();

        if (!string.IsNullOrWhiteSpace(exerciseSearch))
        {
            var s = exerciseSearch.Trim();
            list = list.Where(x =>
                x.Notes.Contains(s, StringComparison.CurrentCultureIgnoreCase) ||
                x.Entries.Any(e => e.Exercise != null &&
                    e.Exercise.Name.Contains(s, StringComparison.CurrentCultureIgnoreCase))).ToList();
        }
        return list;
    }

    public async Task<WorkoutSession?> GetByIdAsync(int id)
    {
        await using var db = new FitnessDbContext();
        return await db.Sessions.AsNoTracking()
            .Include(s => s.Entries).ThenInclude(e => e.Exercise)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    /// <summary>Inserts a new session or replaces an existing one (including its entries).</summary>
    public async Task SaveAsync(WorkoutSession session)
    {
        await using var db = new FitnessDbContext();
        await using var tx = await db.Database.BeginTransactionAsync();

        WorkoutSession target;
        if (session.Id == 0)
        {
            target = new WorkoutSession();
            db.Sessions.Add(target);
        }
        else
        {
            target = await db.Sessions.Include(s => s.Entries).FirstOrDefaultAsync(s => s.Id == session.Id)
                     ?? throw new InvalidOperationException("This workout no longer exists.");
            db.SessionExercises.RemoveRange(target.Entries);
            target.Entries.Clear();
        }

        target.Date = session.Date.Date;
        target.DurationMinutes = session.DurationMinutes;
        target.Notes = session.Notes ?? "";
        foreach (var e in session.Entries)
        {
            target.Entries.Add(new SessionExercise
            {
                ExerciseId = e.ExerciseId,
                Sets = e.Sets,
                Reps = e.Reps,
                WeightKg = e.WeightKg
            });
        }

        await db.SaveChangesAsync();
        await tx.CommitAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var db = new FitnessDbContext();
        var entity = await db.Sessions.FindAsync(id);
        if (entity == null) return;
        db.Sessions.Remove(entity); // entries are removed by cascade
        await db.SaveChangesAsync();
    }

    // ---- Body weight ----

    public async Task<List<BodyMetric>> GetMetricsAsync()
    {
        await using var db = new FitnessDbContext();
        return await db.BodyMetrics.AsNoTracking().OrderBy(m => m.Date).ToListAsync();
    }

    public async Task AddMetricAsync(BodyMetric metric)
    {
        await using var db = new FitnessDbContext();
        db.BodyMetrics.Add(metric);
        await db.SaveChangesAsync();
    }

    public async Task DeleteMetricAsync(int id)
    {
        await using var db = new FitnessDbContext();
        var m = await db.BodyMetrics.FindAsync(id);
        if (m == null) return;
        db.BodyMetrics.Remove(m);
        await db.SaveChangesAsync();
    }
}
