using FitnessTracker.Data;
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Services;

public record PersonalRecord(string Exercise, double WeightKg, DateTime Date);
public record ProgressPoint(DateTime Date, double MaxWeightKg, double Volume);
public record WeeklyVolume(DateTime WeekStart, double Volume);
public record ExerciseSummary(string Exercise, string MuscleGroup, int TimesPerformed, double MaxWeightKg, double TotalVolume);

public class DashboardData
{
    public int TotalSessions { get; init; }
    public int SessionsThisWeek { get; init; }
    public double TotalVolume { get; init; }
    public string TopExercise { get; init; } = "-";
    public int StreakWeeks { get; init; }
    public List<PersonalRecord> RecentPersonalRecords { get; init; } = new();
    public List<WeeklyVolume> Weekly { get; init; } = new();
}

/// <summary>Read-only statistics: dashboard numbers, progress curves, personal records.</summary>
public class StatsService
{
    public static DateTime StartOfWeek(DateTime d)
    {
        int diff = (7 + (int)d.DayOfWeek - (int)DayOfWeek.Monday) % 7;
        return d.Date.AddDays(-diff);
    }

    public async Task<DashboardData> GetDashboardAsync(int weeks = 8)
    {
        await using var db = new FitnessDbContext();
        var sessions = await db.Sessions.AsNoTracking()
            .Include(s => s.Entries).ThenInclude(e => e.Exercise).ToListAsync();

        var thisWeek = StartOfWeek(DateTime.Today);
        var entries = sessions.SelectMany(s => s.Entries.Select(e => (s.Date, Entry: e))).ToList();

        // Top exercise = the one that appears in the most sessions.
        var top = entries.Where(x => x.Entry.Exercise != null)
            .GroupBy(x => x.Entry.Exercise!.Name)
            .OrderByDescending(g => g.Count()).FirstOrDefault()?.Key ?? "-";

        // Weekly streak: consecutive weeks (ending this week or last week) with at least one session.
        var weekSet = sessions.Select(s => StartOfWeek(s.Date)).ToHashSet();
        int streak = 0;
        var cursor = weekSet.Contains(thisWeek) ? thisWeek : thisWeek.AddDays(-7);
        while (weekSet.Contains(cursor)) { streak++; cursor = cursor.AddDays(-7); }

        var weekly = new List<WeeklyVolume>();
        for (int i = weeks - 1; i >= 0; i--)
        {
            var ws = thisWeek.AddDays(-7 * i);
            var vol = entries.Where(x => StartOfWeek(x.Date) == ws).Sum(x => x.Entry.Volume);
            weekly.Add(new WeeklyVolume(ws, vol));
        }

        return new DashboardData
        {
            TotalSessions = sessions.Count,
            SessionsThisWeek = sessions.Count(s => StartOfWeek(s.Date) == thisWeek),
            TotalVolume = entries.Sum(x => x.Entry.Volume),
            TopExercise = top,
            StreakWeeks = streak,
            RecentPersonalRecords = BuildPersonalRecords(sessions).OrderByDescending(p => p.Date).Take(8).ToList(),
            Weekly = weekly
        };
    }

    /// <summary>A personal record is the heaviest weight ever lifted for an exercise (first time it was reached).</summary>
    private static IEnumerable<PersonalRecord> BuildPersonalRecords(IEnumerable<Models.WorkoutSession> sessions)
    {
        return sessions
            .SelectMany(s => s.Entries.Where(e => e.Exercise != null && e.WeightKg > 0)
                .Select(e => (s.Date, e.Exercise!.Name, e.WeightKg)))
            .GroupBy(x => x.Name)
            .Select(g =>
            {
                var best = g.OrderByDescending(x => x.WeightKg).ThenBy(x => x.Date).First();
                return new PersonalRecord(best.Name, best.WeightKg, best.Date);
            });
    }

    public async Task<List<ProgressPoint>> GetExerciseProgressAsync(int exerciseId)
    {
        await using var db = new FitnessDbContext();
        var rows = await db.SessionExercises.AsNoTracking()
            .Where(e => e.ExerciseId == exerciseId)
            .Include(e => e.Session).ToListAsync();

        return rows.Where(r => r.Session != null)
            .GroupBy(r => r.Session!.Date.Date)
            .OrderBy(g => g.Key)
            .Select(g => new ProgressPoint(g.Key, g.Max(r => r.WeightKg), g.Sum(r => r.Volume)))
            .ToList();
    }

    public async Task<List<ExerciseSummary>> GetExerciseSummariesAsync(DateTime? from = null)
    {
        await using var db = new FitnessDbContext();
        var rows = await db.SessionExercises.AsNoTracking()
            .Include(e => e.Exercise).Include(e => e.Session).ToListAsync();

        return rows.Where(r => r.Exercise != null && r.Session != null &&
                               (!from.HasValue || r.Session.Date >= from.Value.Date))
            .GroupBy(r => r.ExerciseId)
            .Select(g => new ExerciseSummary(
                g.First().Exercise!.Name, g.First().Exercise!.MuscleGroup,
                g.Select(x => x.SessionId).Distinct().Count(),
                g.Max(x => x.WeightKg),
                g.Sum(x => x.Volume)))
            .OrderByDescending(s => s.TotalVolume)
            .ToList();
    }
}
