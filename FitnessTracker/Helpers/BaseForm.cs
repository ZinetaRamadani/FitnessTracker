namespace FitnessTracker.Helpers;

/// <summary>
/// Base class for every window/page. Our forms are built in code with sizes written for 96 DPI,
/// so on load we scale all controls (sizes, padding) once by the screen DPI factor.
/// This keeps the layout correct on high-DPI laptops (125%, 150%, ...).
/// </summary>
public class BaseForm : Form
{
    private bool _scaled;

    protected override void OnLoad(EventArgs e)
    {
        if (!_scaled && !DesignMode)
        {
            _scaled = true;
            float factor = DeviceDpi / 96f;
            if (factor > 1.01f) Scale(new SizeF(factor, factor));
        }
        base.OnLoad(e);
    }
}
