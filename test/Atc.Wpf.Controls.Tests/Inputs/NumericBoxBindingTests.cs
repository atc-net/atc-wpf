namespace Atc.Wpf.Controls.Tests.Inputs;

/// <summary>
/// The box corrects its own value (snapping, whole numbers) without replacing a binding on <see cref="NumericBox.Value"/>.
/// </summary>
public sealed class NumericBoxBindingTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaFact]
    public void SnapToMultipleOfInterval_TurnedOn_SnapsTheValueAndKeepsAOneWayBinding()
    {
        var source = new ValueSource { Value = 7.3 };
        var sut = new NumericBox { Interval = 0.5 };
        Bind(sut, source, BindingMode.OneWay);

        sut.SnapToMultipleOfInterval = true;

        Assert.Equal(7.5, sut.Value);
        Assert.NotNull(BindingOperations.GetBindingExpression(sut, NumericBox.ValueProperty));

        source.Value = 3;

        Assert.Equal(3d, sut.Value);
    }

    [StaFact]
    public void SnapToMultipleOfInterval_TurnedOnWithoutAValue_LeavesTheValueEmpty()
    {
        var sut = new NumericBox { Interval = 0.5 };

        sut.SnapToMultipleOfInterval = true;

        Assert.Null(sut.Value);
    }

    [StaFact]
    public void NumericInputMode_SetToNumbers_TruncatesTheValueAndKeepsAOneWayBinding()
    {
        var source = new ValueSource { Value = 7.8 };
        var sut = new NumericBox();
        Bind(sut, source, BindingMode.OneWay);

        sut.NumericInputMode = NumericInput.Numbers;

        Assert.Equal(7d, sut.Value);
        Assert.NotNull(BindingOperations.GetBindingExpression(sut, NumericBox.ValueProperty));

        source.Value = 4;

        Assert.Equal(4d, sut.Value);
    }

    [StaFact]
    public void SnapToMultipleOfInterval_TurnedOn_WritesTheSnappedValueBackThroughATwoWayBinding()
    {
        var source = new ValueSource { Value = 7.3 };
        var sut = new NumericBox { Interval = 0.5 };
        Bind(sut, source, BindingMode.TwoWay);

        sut.SnapToMultipleOfInterval = true;

        Assert.Equal(7.5, source.Value);
        Assert.NotNull(BindingOperations.GetBindingExpression(sut, NumericBox.ValueProperty));
    }

    private static void Bind(
        NumericBox numericBox,
        ValueSource source,
        BindingMode mode)
        => BindingOperations.SetBinding(
            numericBox,
            NumericBox.ValueProperty,
            new Binding(nameof(ValueSource.Value))
            {
                Source = source,
                Mode = mode,
            });

    private sealed class ValueSource : INotifyPropertyChanged
    {
        private double? value;

        public event PropertyChangedEventHandler? PropertyChanged;

        public double? Value
        {
            get => value;
            set
            {
                if (Nullable.Equals(this.value, value))
                {
                    return;
                }

                this.value = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Value)));
            }
        }
    }
}