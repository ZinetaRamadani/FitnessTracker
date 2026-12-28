namespace FitnessTracker.Helpers;

/// <summary>Shared colors, fonts and control factories so every form looks consistent.</summary>
public static class Theme
{
    public static readonly Color Primary = Color.FromArgb(37, 99, 235);
    public static readonly Color PrimaryDark = Color.FromArgb(29, 78, 216);
    public static readonly Color Sidebar = Color.FromArgb(30, 41, 59);
    public static readonly Color SidebarHover = Color.FromArgb(51, 65, 85);
    public static readonly Color Background = Color.FromArgb(241, 245, 249);
    public static readonly Color Card = Color.White;
    public static readonly Color Text = Color.FromArgb(15, 23, 42);
    public static readonly Color Muted = Color.FromArgb(100, 116, 139);
    public static readonly Color Danger = Color.FromArgb(220, 38, 38);
    public static readonly Color Success = Color.FromArgb(22, 163, 74);
    public static readonly Color Border = Color.FromArgb(226, 232, 240);

    public static readonly Font Base = new("Segoe UI", 10f);
    public static readonly Font Bold = new("Segoe UI Semibold", 10f);
    public static readonly Font Title = new("Segoe UI Semibold", 20f);
    public static readonly Font Big = new("Segoe UI Semibold", 22f);

    public static Button MakeButton(string text, Color? back = null, int width = 110)
    {
        var color = back ?? Primary;
        var b = new Button
        {
            Text = text,
            Width = width,
            Height = 34,
            FlatStyle = FlatStyle.Flat,
            BackColor = color,
            ForeColor = Color.White,
            Font = Bold,
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 8, 0)
        };
        b.FlatAppearance.BorderSize = 0;
        return b;
    }

    public static Label MakeLabel(string text, Font? font = null, Color? color = null) => new()
    {
        Text = text,
        AutoSize = true,
        Font = font ?? Base,
        ForeColor = color ?? Text,
        Margin = new Padding(0, 6, 8, 0)
    };

    public static Label MakeTitle(string text) => new()
    {
        Text = text,
        AutoSize = true,
        Font = Title,
        ForeColor = Text,
        Dock = DockStyle.Top,
        Padding = new Padding(0, 0, 0, 8)
    };

    /// <summary>Applies a clean, read-only look to a DataGridView.</summary>
    public static void StyleGrid(DataGridView g)
    {
        g.BackgroundColor = Card;
        g.BorderStyle = BorderStyle.None;
        g.EnableHeadersVisualStyles = false;
        g.ColumnHeadersDefaultCellStyle.BackColor = Sidebar;
        g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        g.ColumnHeadersDefaultCellStyle.Font = Bold;
        g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Sidebar;
        g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
        g.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        g.ColumnHeadersHeight = 36;
        g.DefaultCellStyle.Font = Base;
        g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
        g.DefaultCellStyle.SelectionForeColor = Text;
        g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        g.GridColor = Border;
        g.RowHeadersVisible = false;
        g.RowTemplate.Height = 30;
        g.AllowUserToAddRows = false;
        g.AllowUserToDeleteRows = false;
        g.AllowUserToResizeRows = false;
        g.ReadOnly = true;
        g.MultiSelect = false;
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        g.AutoGenerateColumns = false;
        g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
    }

    public static Panel MakeCard() => new()
    {
        BackColor = Card,
        Padding = new Padding(14),
        Margin = new Padding(0, 0, 12, 12)
    };

    /// <summary>Turns a form into a borderless page that can be embedded into the main window.</summary>
    public static void MakePage(Form f)
    {
        f.TopLevel = false;
        f.FormBorderStyle = FormBorderStyle.None;
        f.Dock = DockStyle.Fill;
        f.BackColor = Background;
        f.Font = Base;
        f.Padding = new Padding(20);
    }
}
