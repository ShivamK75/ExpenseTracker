using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using ExpenseTracker.ViewModels;

namespace ExpenseTracker;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        // Initializes the window and loads the XAML-defined UI.
        InitializeComponent();
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        // Seeds initial data and sets the status when the window finishes loading.
        if (DataContext is MainViewModel viewModel)
        {
            viewModel.InitializeSampleData();
            viewModel.StatusMessage = "Ready to track expenses.";
        }
    }

    private void Window_Closing(object? sender, CancelEventArgs e)
    {
        // Confirms exit to handle the window lifecycle closing event.
        var result = MessageBox.Show(
            "Are you sure you want to exit the Expense Tracker?",
            "Exit",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes)
        {
            e.Cancel = true;
        }
    }

    private void ExpenseGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        // Updates the status bar when a user selects an expense in the grid.
        if (DataContext is MainViewModel viewModel)
        {
            viewModel.StatusMessage = viewModel.SelectedExpense is null
                ? "No expense selected."
                : $"Selected {viewModel.SelectedExpense.Category} expense.";
        }
    }
}
