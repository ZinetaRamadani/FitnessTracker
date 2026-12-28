namespace FitnessTracker.Helpers;

/// <summary>Friendly message boxes used across the app.</summary>
public static class Msg
{
    private const string Caption = "Fitness Tracker";

    public static void Info(string text) =>
        MessageBox.Show(text, Caption, MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static void Warn(string text) =>
        MessageBox.Show(text, Caption, MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static void Error(string text) =>
        MessageBox.Show(text, Caption, MessageBoxButtons.OK, MessageBoxIcon.Error);

    public static bool Confirm(string text) =>
        MessageBox.Show(text, Caption, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    /// <summary>Shows a readable error for an unexpected exception without crashing the app.</summary>
    public static void Failure(string action, Exception ex) =>
        Error($"Something went wrong while {action}.\n\n{ex.Message}");
}
