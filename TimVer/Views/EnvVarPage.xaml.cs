// Copyright (c) Tim Kennedy. All Rights Reserved. Licensed under the MIT License.

namespace TimVer.Views;

/// <summary>
/// Interaction logic for EnvVarPage.xaml
/// </summary>
public partial class EnvVarPage : UserControl
{
    public EnvVarPage()
    {
        InitializeComponent();
        EnvVarViewModel.StaticPropertyChanged += EnvVarViewModel_StaticPropertyChanged!;
    }

    private void EnvVarViewModel_StaticPropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        FilterTheGrid(EnvVarViewModel.FilterText);
    }

    #region Filter the datagrid
    /// <summary>
    /// Filters the grid.
    /// </summary>
    private void FilterTheGrid(string filterText)
    {
        if (string.IsNullOrEmpty(filterText))
        {
            EnvDataGrid.Items.Filter = _ => true;
        }
        else if (filterText.StartsWith('!'))
        {
            filterText = filterText[1..].TrimStart(' ');
            EnvDataGrid.Items.Filter = o =>
            {
                EnvVariable? envVariable = o as EnvVariable;
                return !envVariable!.Variable!.Contains(filterText, StringComparison.CurrentCultureIgnoreCase);
            };
        }
        else
        {
            EnvDataGrid.Items.Filter = o =>
            {
                EnvVariable? envVariable = o as EnvVariable;
                return envVariable!.Variable!.Contains(filterText, StringComparison.CurrentCultureIgnoreCase);
            };
        }

        SnackbarMsg.ClearAndQueueMessage(
             EnvDataGrid.Items.Count == 1
                    ? GetStringResource("MsgText_FilterOneRowShown")
                    : string.Format(CultureInfo.InvariantCulture, MsgTextFilterRowsShown, EnvDataGrid.Items.Count), 2000);
    }
    #endregion Filter the datagrid

    /// <summary>
    /// Partially handles the Click event of the Button control. Returns the selected row in the parent DataGrid to the
    /// unselected state. There is also a relay command that handles the copy to clipboard functionality. This is a
    /// workaround necessitated by having a button in a DataGrid row. There may be a better way to do this, but this
    /// works for now.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The event data.</param>
    private void CopyButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button)
        {
            return;
        }
        DataGridRow? row = MainWindowHelpers.FindParent<DataGridRow>(button);
        if (row is null)
        {
            return;
        }
        row.IsSelected = false;
    }
}
