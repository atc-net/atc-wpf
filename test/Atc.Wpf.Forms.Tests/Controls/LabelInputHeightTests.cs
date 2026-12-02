namespace Atc.Wpf.Forms.Tests.Controls;

/// <summary>
/// Every themed label input keeps its height when its value is set or cleared, so a form doesn't jump when a field is
/// filled in or cleared; and the clear button of the number boxes really resets the number.
/// </summary>
public sealed class LabelInputHeightTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaFact]
    public void EveryLabelInput_HasTheSameHeight_WithAndWithoutAValue()
    {
        _ = typeof(Atc.Wpf.MarkupExtensions.StaticResourceExtension).Assembly;
        RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);
        var resources = new ResourceDictionary();
        foreach (var uri in new[]
                 {
                     "pack://application:,,,/Atc.Wpf.Theming;component/Styles/Default.xaml",
                     "pack://application:,,,/Atc.Wpf.Theming;component/Styles/Themes/Light.Blue.xaml",
                     "pack://application:,,,/Atc.Wpf.Controls;component/Styles/Controls.xaml",
                 })
        {
            resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri(uri, UriKind.Absolute) });
        }

        var textBox = new LabelTextBox { ShowClearTextButton = true };
        var comboBox = new LabelComboBox
        {
            ShowClearTextButton = true,
            Items = new Dictionary<string, string>(StringComparer.Ordinal) { ["DK"] = "Denmark" },
        };
        var country = new LabelCountrySelector { ShowClearTextButton = true, UpdateUiCultureOnChangeEvent = false };
        var datePicker = new LabelDatePicker();
        var timePicker = new LabelTimePicker();
        var dateTimePicker = new LabelDateTimePicker();
        var colorPicker = new LabelColorPicker { ShowClearTextButton = true };
        var filePicker = new LabelFilePicker { ShowClearTextButton = true };
        var timeZone = new LabelTimeZonePicker { ShowClearTextButton = true };
        var endpoint = new LabelEndpointBox();
        var decimalBox = new LabelDecimalBox { ShowClearTextButton = true };
        var fontSize = new LabelFontSizeSelector { ShowClearTextButton = true };
        var panel = new StackPanel { Width = 500 };
        foreach (var element in new FrameworkElement[] { textBox, comboBox, country, datePicker, timePicker, dateTimePicker, colorPicker, filePicker, timeZone, endpoint, decimalBox, fontSize })
        {
            panel.Children.Add(element);
        }

        var window = new Window
        {
            Resources = resources,
            Content = panel,
            Width = 600,
            Height = 1000,
            Left = -10000,
            Top = -10000,
            WindowStyle = WindowStyle.None,
            ShowInTaskbar = false,
            ShowActivated = false,
        };
        try
        {
            window.Show();
            Pump();
            var lines = new List<string>();

            void Measure(
                string name,
                FrameworkElement element,
                Action setValue,
                Action clearValue)
            {
                setValue();
                Pump();
                var withValue = element.ActualHeight;
                clearValue();
                Pump();
                var without = element.ActualHeight;
                if (!withValue.IsEqual(without))
                {
                    lines.Add($"{name}: with a value {withValue:0.##} px, empty {without:0.##} px");
                }
            }

            var date = new DateTime(2026, 12, 2, 10, 30, 0, DateTimeKind.Local);
            Measure("LabelTextBox", textBox, () => textBox.Text = "Hello", () => textBox.Text = string.Empty);
            Measure("LabelComboBox", comboBox, () => comboBox.SelectedKey = "DK", () => comboBox.SelectedKey = string.Empty);
            Measure("LabelCountrySelector", country, () => country.SelectedKey = "1030", () => country.SelectedKey = string.Empty);
            Measure("LabelDatePicker", datePicker, () => datePicker.SelectedDate = date, () => datePicker.SelectedDate = null);
            Measure("LabelTimePicker", timePicker, () => timePicker.SelectedTime = date, () => timePicker.SelectedTime = null);
            Measure("LabelDateTimePicker", dateTimePicker, () => dateTimePicker.SelectedDate = date, () => dateTimePicker.SelectedDate = null);
            Measure("LabelColorPicker", colorPicker, () => colorPicker.ColorValue = Colors.Red, () => colorPicker.InnerColorPicker.ClearColor());
            Measure("LabelFilePicker", filePicker, () => filePicker.Value = new FileInfo(@"C:\Temp\a.txt"), () => filePicker.Value = null);
            Measure("LabelTimeZonePicker", timeZone, () => timeZone.Value = TimeZoneInfo.Utc, () => timeZone.Value = null);
            Measure("LabelEndpointBox", endpoint, () => endpoint.Value = new Uri("http://localhost:8080"), () => endpoint.Value = null);
            Measure("LabelDecimalBox", decimalBox, () => decimalBox.Value = 5m, () => decimalBox.Value = 0m);
            Measure("LabelFontSizeSelector", fontSize, () => fontSize.SelectedFontSize = 12, () => fontSize.SelectedFontSize = null);

            Assert.True(lines.Count == 0, string.Join(Environment.NewLine, lines));
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void TheClearButton_OfTheNumberBoxes_ResetsTheNumber()
    {
        var resources = CreateResources();
        var integerBox = new LabelIntegerBox { ShowClearTextButton = true, Value = 5 };
        var decimalBox = new LabelDecimalBox { ShowClearTextButton = true, Value = 2.5m };
        var xyBox = new LabelIntegerXyBox { ShowClearTextButton = true, ValueX = 3, ValueY = 4 };
        var panel = new StackPanel { Width = 500 };
        panel.Children.Add(integerBox);
        panel.Children.Add(decimalBox);
        panel.Children.Add(xyBox);
        var window = CreateWindow(resources, panel);
        try
        {
            window.Show();
            Pump();

            Click(ClearButtonOf(integerBox.FindChildren<IntegerBox>().Single()));
            Click(ClearButtonOf(decimalBox.FindChildren<DecimalBox>().Single()));
            Click(ClearButtonOf(xyBox.FindChildren<IntegerBox>().First()));
            Pump();

            Assert.Equal(0, integerBox.Value);
            Assert.Equal(0m, decimalBox.Value);

            // The two-number box resets at once; like typed text, its value reaches the label control (and the
            // view model behind it) when the focus leaves the box (its values bind with UpdateSourceTrigger=LostFocus).
            var inner = xyBox.FindChildren<IntegerXyBox>().Single();
            Assert.Equal(0, inner.ValueX);
            Assert.Equal(4, inner.ValueY);
            inner.GetBindingExpression(IntegerXyBox.ValueXProperty)?.UpdateSource();
            Assert.Equal(0, xyBox.ValueX);
        }
        finally
        {
            window.Close();
        }
    }

    private static Button ClearButtonOf(DependencyObject numberBox)
        => numberBox.FindChildren<Button>(forceUsingTheVisualTreeHelper: true)
            .Single(x => string.Equals(x.Name, "PART_ClearTextButton", StringComparison.Ordinal));

    private static void Click(Button button)
        => ((IInvokeProvider)new ButtonAutomationPeer(button).GetPattern(PatternInterface.Invoke)!).Invoke();

    private static ResourceDictionary CreateResources()
    {
        _ = typeof(Atc.Wpf.MarkupExtensions.StaticResourceExtension).Assembly;
        RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);
        var resources = new ResourceDictionary();
        foreach (var uri in new[]
                 {
                     "pack://application:,,,/Atc.Wpf.Theming;component/Styles/Default.xaml",
                     "pack://application:,,,/Atc.Wpf.Theming;component/Styles/Themes/Light.Blue.xaml",
                     "pack://application:,,,/Atc.Wpf.Controls;component/Styles/Controls.xaml",
                 })
        {
            resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri(uri, UriKind.Absolute) });
        }

        return resources;
    }

    private static Window CreateWindow(
        ResourceDictionary resources,
        object content)
        => new()
        {
            Resources = resources,
            Content = content,
            Width = 600,
            Height = 600,
            Left = -10000,
            Top = -10000,
            WindowStyle = WindowStyle.None,
            ShowInTaskbar = false,
            ShowActivated = false,
        };

    private static void Pump()
        => Dispatcher.CurrentDispatcher.Invoke(static () => { }, DispatcherPriority.ContextIdle);
}