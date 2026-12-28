using System.Reflection;

namespace FitnessTracker.Helpers;

/// <summary>
/// Binds a list to a DataGridView and sorts it when a column header is clicked
/// (click again to reverse the direction).
/// </summary>
public class SortableGrid<T>
{
    private readonly DataGridView _grid;
    private List<T> _items = new();
    private string? _sortProperty;
    private bool _ascending = true;

    public SortableGrid(DataGridView grid)
    {
        _grid = grid;
        _grid.ColumnHeaderMouseClick += OnHeaderClick;
    }

    public List<T> Items => _items;

    public T? Selected => _grid.CurrentRow?.DataBoundItem is T item ? item : default;

    public void Bind(List<T> items)
    {
        var selectedIndex = _grid.CurrentRow?.Index ?? -1;
        _items = items;
        ApplySort();
        if (selectedIndex >= 0 && selectedIndex < _grid.Rows.Count)
            _grid.CurrentCell = _grid.Rows[selectedIndex].Cells[0];
    }

    private void OnHeaderClick(object? sender, DataGridViewCellMouseEventArgs e)
    {
        var prop = _grid.Columns[e.ColumnIndex].DataPropertyName;
        if (string.IsNullOrEmpty(prop)) return;

        _ascending = _sortProperty == prop ? !_ascending : true;
        _sortProperty = prop;
        ApplySort();
    }

    private void ApplySort()
    {
        if (_sortProperty != null)
        {
            PropertyInfo? pi = typeof(T).GetProperty(_sortProperty);
            if (pi != null)
            {
                _items = (_ascending
                    ? _items.OrderBy(x => pi.GetValue(x))
                    : _items.OrderByDescending(x => pi.GetValue(x))).ToList();
            }
        }

        _grid.DataSource = null;
        _grid.DataSource = _items;

        foreach (DataGridViewColumn c in _grid.Columns)
        {
            c.SortMode = DataGridViewColumnSortMode.Programmatic;
            c.HeaderCell.SortGlyphDirection = c.DataPropertyName == _sortProperty
                ? (_ascending ? SortOrder.Ascending : SortOrder.Descending)
                : SortOrder.None;
        }
    }

    public static void AddColumn(DataGridView grid, string header, string property, float weight = 1f, string? format = null)
    {
        var col = new DataGridViewTextBoxColumn
        {
            HeaderText = header,
            DataPropertyName = property,
            FillWeight = weight * 100,
            SortMode = DataGridViewColumnSortMode.Programmatic,
            MinimumWidth = 60
        };
        if (format != null) col.DefaultCellStyle.Format = format;
        grid.Columns.Add(col);
    }
}
