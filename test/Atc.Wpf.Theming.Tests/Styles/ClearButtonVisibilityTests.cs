namespace Atc.Wpf.Theming.Tests.Styles;

/// <summary>
/// The clear button (TextBoxHelper.ClearTextButton) of the text box, combo box and password box is shown only when it
/// would do something: it is hidden (its place kept, so nothing moves) while the field is empty, read-only or
/// disabled, and collapsed when it isn't wanted.
/// </summary>
public sealed class ClearButtonVisibilityTests
{
    [StaFact]
    public void TextBox_TheClearButton_ShowsOnlyWithText_AndNotWhenReadOnlyOrDisabled()
    {
        var resources = ThemedWindow.CreateResources();
        var sut = new TextBox { Style = (Style)resources["AtcApps.Styles.TextBox"] };
        TextBoxHelper.SetClearTextButton(sut, true);
        var window = ThemedWindow.Show(resources, sut);

        try
        {
            var button = ClearButton(sut);

            Assert.Equal(Visibility.Hidden, button.Visibility);

            sut.Text = "Hello";
            ThemedWindow.Pump();

            Assert.Equal(Visibility.Visible, button.Visibility);

            sut.IsReadOnly = true;
            ThemedWindow.Pump();

            Assert.Equal(Visibility.Hidden, button.Visibility);

            sut.IsReadOnly = false;
            sut.IsEnabled = false;
            ThemedWindow.Pump();

            Assert.Equal(Visibility.Hidden, button.Visibility);

            sut.IsEnabled = true;
            TextBoxHelper.SetClearTextButton(sut, false);
            ThemedWindow.Pump();

            Assert.Equal(Visibility.Collapsed, button.Visibility);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void ComboBox_TheClearButton_ShowsOnlyWithASelection()
    {
        var resources = ThemedWindow.CreateResources();
        var sut = new ComboBox
        {
            Style = (Style)resources["AtcApps.Styles.ComboBox"],
            ItemsSource = new[] { "Red", "Green" },
        };
        TextBoxHelper.SetClearTextButton(sut, true);
        var window = ThemedWindow.Show(resources, sut);

        try
        {
            var button = ClearButton(sut);

            Assert.Equal(Visibility.Hidden, button.Visibility);

            sut.SelectedIndex = 1;
            ThemedWindow.Pump();

            Assert.Equal(Visibility.Visible, button.Visibility);

            sut.SelectedIndex = -1;
            ThemedWindow.Pump();

            Assert.Equal(Visibility.Hidden, button.Visibility);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>
    /// An item template bound on the empty selection box gave binding errors (path not found on String) after a clear.
    /// </summary>
    [StaFact]
    public void ComboBox_WithoutASelection_TheSelectionBoxGetsNoItemTemplate()
    {
        var resources = ThemedWindow.CreateResources();
        var itemTemplate = new DataTemplate();
        var sut = new ComboBox
        {
            Style = (Style)resources["AtcApps.Styles.ComboBox"],
            ItemsSource = new[] { "Red", "Green" },
            ItemTemplate = itemTemplate,
            SelectedIndex = 0,
        };
        var window = ThemedWindow.Show(resources, sut);

        try
        {
            var selectionBox = (ContentPresenter)sut.Template.FindName("SelectionBoxContent", sut);

            Assert.Same(itemTemplate, selectionBox.ContentTemplate);

            sut.SelectedItem = null;
            ThemedWindow.Pump();

            Assert.Null(selectionBox.ContentTemplate);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void PasswordBox_TheClearButton_ShowsOnlyWithAPassword()
    {
        var resources = ThemedWindow.CreateResources();
        resources.MergedDictionaries.Add(new ResourceDictionary
        {
            Source = new Uri("pack://application:,,,/Atc.Wpf.Theming;component/Styles/BaseControls/PasswordBox.xaml", UriKind.Absolute),
        });
        var sut = new PasswordBox { Style = (Style)resources["AtcApps.Styles.PasswordBox"] };
        TextBoxHelper.SetClearTextButton(sut, true);
        var window = ThemedWindow.Show(resources, sut);

        try
        {
            var button = ClearButton(sut);

            Assert.Equal(Visibility.Hidden, button.Visibility);

            sut.Password = "secret";
            ThemedWindow.Pump();

            Assert.Equal(Visibility.Visible, button.Visibility);
        }
        finally
        {
            window.Close();
        }
    }

    private static Button ClearButton(DependencyObject root)
        => root.FindChildren<Button>(forceUsingTheVisualTreeHelper: true)
            .Single(x => string.Equals(x.Name, "PART_ClearTextButton", StringComparison.Ordinal));
}