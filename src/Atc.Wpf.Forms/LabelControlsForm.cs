// ReSharper disable LoopCanBeConvertedToQuery
namespace Atc.Wpf.Forms;

/// <summary>
/// A form of label controls laid out in rows and columns.
/// </summary>
public sealed class LabelControlsForm : ILabelControlsForm
{
    private const int GroupBoxWidthForSpace = 20;
    private const int GroupBoxWidthForMargin = 10;

    /// <inheritdoc />
    public IList<ILabelControlsFormRow>? Rows { get; set; }

    /// <inheritdoc />
    public void AddColumn(IList<ILabelControlBase> labelControls)
    {
        ArgumentNullException.ThrowIfNull(labelControls);

        var labelControlsFormColumn = new LabelControlsFormColumn(labelControls);

        AddColumn(labelControlsFormColumn);
    }

    /// <inheritdoc />
    public void AddColumn(ILabelControlsFormColumn labelControlsFormColumn)
    {
        ArgumentNullException.ThrowIfNull(labelControlsFormColumn);

        Rows ??= new List<ILabelControlsFormRow>();

        // Each group gets a column of its own, except the named groups of a generated model, which stay in their type's
        // column, under its group.
        var columnKeys = LabelControlsFormColumn.GetColumnKeys(labelControlsFormColumn.LabelControls);
        if (columnKeys.Count > 1)
        {
            var row = new LabelControlsFormRow
            {
                Columns = new List<ILabelControlsFormColumn>(),
            };

            foreach (var columnKey in columnKeys)
            {
                var labelControls = labelControlsFormColumn.LabelControls
                    .Where(x => string.Equals(LabelControlsFormColumn.GetColumnKey(x), columnKey, StringComparison.Ordinal))
                    .ToList();
                row.Columns.Add(new LabelControlsFormColumn(labelControls));
            }

            Rows.Add(row);
        }
        else
        {
            if (Rows.Count > 0)
            {
                Rows[0].Columns ??= new List<ILabelControlsFormColumn>();
                Rows[0].Columns!.Add(labelControlsFormColumn);
            }
            else
            {
                Rows.Add(new LabelControlsFormRow(labelControlsFormColumn));
            }
        }
    }

    /// <inheritdoc />
    public void Clear()
    {
        Rows = new List<ILabelControlsFormRow>();
    }

    /// <inheritdoc />
    public bool HasMultiGroupIdentifiers()
    {
        if (Rows is null)
        {
            return false;
        }

        foreach (var row in Rows)
        {
            if (row.Columns is null)
            {
                continue;
            }

            var uniqGroupIdentifier = new List<string?>();

            foreach (var column in row.Columns)
            {
                foreach (var groupIdentifier in column.GetGroupIdentifiers())
                {
                    if (!uniqGroupIdentifier.Contains(
                            groupIdentifier,
                            StringComparer.Ordinal))
                    {
                        uniqGroupIdentifier.Add(groupIdentifier);
                    }
                }
            }

            if (uniqGroupIdentifier.Count > 1)
            {
                return true;
            }
        }

        return false;
    }

    /// <inheritdoc />
    public int GetMaxHeight()
    {
        if (Rows is null)
        {
            return 0;
        }

        var rowHeight = 0;

        foreach (var row in Rows)
        {
            if (row.Columns is null)
            {
                continue;
            }

            rowHeight += row.Columns
                .Select(x => x.CalculateHeight())
                .Concat([0])
                .Max();
        }

        return rowHeight;
    }

    /// <inheritdoc />
    public int GetMaxWidth()
    {
        if (Rows is null)
        {
            return 0;
        }

        var rowMaxWidth = 0;

        foreach (var row in Rows)
        {
            if (row.Columns is null)
            {
                continue;
            }

            var controlsWidth = 0;
            var marginOffset = 0;

            if (row.Columns.Count > 0)
            {
                var numberOfColumnsWithGroupBox = 0;

                foreach (var column in row.Columns)
                {
                    if (column.UseGroupBox)
                    {
                        numberOfColumnsWithGroupBox++;
                    }

                    controlsWidth = column.ControlWidth;
                }

                if (numberOfColumnsWithGroupBox > 0)
                {
                    marginOffset += numberOfColumnsWithGroupBox * (GroupBoxWidthForSpace + GroupBoxWidthForMargin);
                }
            }

            var columnMaxWidth = (row.Columns.Count * controlsWidth) + marginOffset;
            if (columnMaxWidth > rowMaxWidth)
            {
                rowMaxWidth = columnMaxWidth;
            }
        }

        return rowMaxWidth;
    }

    /// <inheritdoc />
    public Panel GeneratePanel()
    {
        var stackPanelRoot = new StackPanel
        {
            Orientation = Orientation.Vertical,
        };

        if (Rows is null)
        {
            return stackPanelRoot;
        }

        foreach (var row in Rows)
        {
            if (row.Columns is null)
            {
                continue;
            }

            var stackPanelRow = new StackPanel
            {
                Orientation = Orientation.Horizontal,
            };

            foreach (var column in row.Columns)
            {
                stackPanelRow.Children.Add(column.GeneratePanel());
            }

            stackPanelRoot.Children.Add(stackPanelRow);
        }

        return stackPanelRoot;
    }

    /// <inheritdoc />
    public bool IsValid()
    {
        if (Rows is null)
        {
            return true;
        }

        var isAllValid = true;

        foreach (var row in Rows)
        {
            if (row.Columns is null)
            {
                continue;
            }

            foreach (var column in row.Columns)
            {
                if (!column.IsValid())
                {
                    isAllValid = false;
                }
            }
        }

        return isAllValid;
    }

    /// <inheritdoc />
    public Dictionary<string, object> GetKeyValues()
    {
        if (Rows is null)
        {
            return new Dictionary<string, object>(StringComparer.Ordinal);
        }

        var result = new Dictionary<string, object>(StringComparer.Ordinal);

        foreach (var row in Rows)
        {
            if (row.Columns is null)
            {
                continue;
            }

            foreach (var column in row.Columns)
            {
                foreach (var item in column.GetKeyValues())
                {
                    // Two controls with the same identifier map to the same model property: the last one wins.
                    if (result.ContainsKey(item.Key))
                    {
                        Trace.TraceWarning($"{nameof(LabelControlsForm)}: more than one control has the identifier '{item.Key}'; the last value is used.");
                    }

                    result[item.Key] = item.Value;
                }
            }
        }

        return result;
    }

    /// <inheritdoc />
    public override string ToString()
    {
        if (Rows is null)
        {
            return "No LabelControls";
        }

        var rowLineInfo = new List<string>();

        for (var i = 0; i < Rows.Count; i++)
        {
            var row = Rows[i];
            var totalRowHeight = row.Columns?.Sum(x => x.CalculateHeight()) ?? 0;
            rowLineInfo.Add($"Row {i}: ColCount={row.Columns?.Count ?? 0}, TotalRowHeight={totalRowHeight}");
        }

        return string.Join(" # ", rowLineInfo);
    }
}