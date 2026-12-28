using System.Globalization;
using System.Text;
using System.Text.Json;
using FitnessTracker.Models;

namespace FitnessTracker.Services;

/// <summary>Export/import of exercises and workouts as CSV or JSON.</summary>
public class ExportService
{
    private static readonly JsonSerializerOptions JsonOpts = new() { WriteIndented = true };

    // ---- Export ----

    public async Task ExportExercisesAsync(IEnumerable<Exercise> exercises, string path)
    {
        var list = exercises.Select(e => new { e.Name, e.MuscleGroup, e.Equipment }).ToList();
        if (IsJson(path))
        {
            await File.WriteAllTextAsync(path, JsonSerializer.Serialize(list, JsonOpts), Encoding.UTF8);
            return;
        }
        var sb = new StringBuilder("Name,MuscleGroup,Equipment\r\n");
        foreach (var e in list) sb.AppendLine(Csv(e.Name, e.MuscleGroup, e.Equipment));
        await File.WriteAllTextAsync(path, sb.ToString(), Encoding.UTF8);
    }

    public async Task ExportSessionsAsync(IEnumerable<WorkoutSession> sessions, string path)
    {
        var rows = sessions.OrderBy(s => s.Date).SelectMany(s =>
            s.Entries.DefaultIfEmpty().Select(e => new
            {
                Date = s.Date.ToString("yyyy-MM-dd"),
                s.DurationMinutes,
                Exercise = e?.Exercise?.Name ?? "",
                Sets = e?.Sets ?? 0,
                Reps = e?.Reps ?? 0,
                WeightKg = e?.WeightKg ?? 0,
                s.Notes
            })).ToList();

        if (IsJson(path))
        {
            await File.WriteAllTextAsync(path, JsonSerializer.Serialize(rows, JsonOpts), Encoding.UTF8);
            return;
        }
        var sb = new StringBuilder("Date,DurationMinutes,Exercise,Sets,Reps,WeightKg,Notes\r\n");
        foreach (var r in rows)
            sb.AppendLine(Csv(r.Date, r.DurationMinutes.ToString(CultureInfo.InvariantCulture), r.Exercise,
                r.Sets.ToString(CultureInfo.InvariantCulture), r.Reps.ToString(CultureInfo.InvariantCulture),
                r.WeightKg.ToString(CultureInfo.InvariantCulture), r.Notes));
        await File.WriteAllTextAsync(path, sb.ToString(), Encoding.UTF8);
    }

    // ---- Import ----

    /// <summary>Reads exercises from a .json or .csv file. Throws <see cref="FormatException"/> on bad files.</summary>
    public async Task<List<Exercise>> ReadExercisesAsync(string path)
    {
        var text = await File.ReadAllTextAsync(path, Encoding.UTF8);
        try
        {
            if (IsJson(path))
            {
                var items = JsonSerializer.Deserialize<List<Exercise>>(text,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                return items ?? new List<Exercise>();
            }
        }
        catch (JsonException ex)
        {
            throw new FormatException("The JSON file is not valid: " + ex.Message, ex);
        }

        var result = new List<Exercise>();
        var lines = ParseCsv(text);
        if (lines.Count == 0) return result;

        int start = lines[0].Count > 0 && lines[0][0].Trim().Equals("Name", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
        for (int i = start; i < lines.Count; i++)
        {
            var f = lines[i];
            if (f.Count == 0 || string.IsNullOrWhiteSpace(f[0])) continue;
            result.Add(new Exercise
            {
                Name = f[0],
                MuscleGroup = f.Count > 1 ? f[1] : "",
                Equipment = f.Count > 2 ? f[2] : ""
            });
        }
        return result;
    }

    // ---- helpers ----

    private static bool IsJson(string path) =>
        string.Equals(Path.GetExtension(path), ".json", StringComparison.OrdinalIgnoreCase);

    private static string Csv(params string[] fields) => string.Join(",", fields.Select(f =>
    {
        f ??= "";
        return f.IndexOfAny(new[] { ',', '"', '\r', '\n' }) >= 0 ? "\"" + f.Replace("\"", "\"\"") + "\"" : f;
    }));

    /// <summary>Minimal RFC-4180 CSV parser (quotes, commas and line breaks inside quotes).</summary>
    private static List<List<string>> ParseCsv(string text)
    {
        var rows = new List<List<string>>();
        var row = new List<string>();
        var field = new StringBuilder();
        bool inQuotes = false;

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (inQuotes)
            {
                if (c == '"')
                {
                    if (i + 1 < text.Length && text[i + 1] == '"') { field.Append('"'); i++; }
                    else inQuotes = false;
                }
                else field.Append(c);
            }
            else if (c == '"') inQuotes = true;
            else if (c == ',') { row.Add(field.ToString()); field.Clear(); }
            else if (c == '\r') { /* ignore */ }
            else if (c == '\n')
            {
                row.Add(field.ToString()); field.Clear();
                rows.Add(row); row = new List<string>();
            }
            else field.Append(c);
        }
        if (field.Length > 0 || row.Count > 0) { row.Add(field.ToString()); rows.Add(row); }
        return rows;
    }
}
