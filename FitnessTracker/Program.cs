using FitnessTracker.Data;
using FitnessTracker.Forms;
using FitnessTracker.Helpers;

namespace FitnessTracker;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Last line of defence: unexpected errors show a message instead of crashing the app.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => Msg.Failure("running the application", e.Exception);

        try
        {
            DbInitializer.Initialize();
        }
        catch (Exception ex)
        {
            Msg.Error("The database could not be opened.\n\n" + ex.Message +
                      "\n\nLocation: " + FitnessDbContext.DbPath);
            return;
        }

        Application.Run(new MainForm());
    }
}
