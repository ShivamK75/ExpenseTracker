using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ExpenseTracker.Models;
using ExpenseTracker.Utilities;

namespace ExpenseTracker.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private ExpenseItem? _selectedExpense;
    private string _newDescription = string.Empty;
    private string? _newCategory;
    private DateTime _newDate = DateTime.Today;
    private string _newAmount = string.Empty;
    private decimal _totalAmount;
    private string _statusMessage = "";

    public MainViewModel()
    {
        Categories = new ObservableCollection<string>
        {
            "Food",
            "Housing",
            "Transportation",
            "Utilities",
            "Entertainment",
            "Healthcare",
            "Other"
        };

        Expenses = new ObservableCollection<ExpenseItem>();
        CategoryTotals = new ObservableCollection<CategoryTotal>();

        AddExpenseCommand = new RelayCommand(_ => AddExpense(), _ => CanAddExpense());
        RemoveSelectedCommand = new RelayCommand(_ => RemoveSelected(), _ => SelectedExpense is not null);
        ClearFormCommand = new RelayCommand(_ => ClearForm());
    }

    public ObservableCollection<ExpenseItem> Expenses { get; }

    public ObservableCollection<string> Categories { get; }

    public ObservableCollection<CategoryTotal> CategoryTotals { get; }

    public ExpenseItem? SelectedExpense
    {
        get => _selectedExpense;
        set
        {
            if (SetProperty(ref _selectedExpense, value))
            {
                RaiseCommandChanges();
            }
        }
    }

    public string NewDescription
    {
        get => _newDescription;
        set
        {
            if (SetProperty(ref _newDescription, value))
            {
                RaiseCommandChanges();
            }
        }
    }

    public string? NewCategory
    {
        get => _newCategory;
        set
        {
            if (SetProperty(ref _newCategory, value))
            {
                RaiseCommandChanges();
            }
        }
    }

    public DateTime NewDate
    {
        get => _newDate;
        set => SetProperty(ref _newDate, value);
    }

    public string NewAmount
    {
        get => _newAmount;
        set
        {
            if (SetProperty(ref _newAmount, value))
            {
                RaiseCommandChanges();
            }
        }
    }

    public decimal TotalAmount
    {
        get => _totalAmount;
        private set => SetProperty(ref _totalAmount, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    public ICommand AddExpenseCommand { get; }

    public ICommand RemoveSelectedCommand { get; }

    public ICommand ClearFormCommand { get; }

    public event PropertyChangedEventHandler? PropertyChanged;

    public void InitializeSampleData()
    {
        if (Expenses.Count > 0)
        {
            return;
        }

        Expenses.Add(new ExpenseItem
        {
            Date = DateTime.Today.AddDays(-1),
            Category = "Food",
            Description = "Groceries",
            Amount = 54.20m
        });
        Expenses.Add(new ExpenseItem
        {
            Date = DateTime.Today.AddDays(-2),
            Category = "Transportation",
            Description = "Metro pass",
            Amount = 22.50m
        });
        Expenses.Add(new ExpenseItem
        {
            Date = DateTime.Today,
            Category = "Entertainment",
            Description = "Streaming subscription",
            Amount = 14.99m
        });
        Expenses.Add(new ExpenseItem
        {
            Date = DateTime.Today.AddDays(-3),
            Category = "Utilities",
            Description = "Electric bill",
            Amount = 86.30m
        });
        Expenses.Add(new ExpenseItem
        {
            Date = DateTime.Today.AddDays(-4),
            Category = "Healthcare",
            Description = "Pharmacy pickup",
            Amount = 27.45m
        });
        Expenses.Add(new ExpenseItem
        {
            Date = DateTime.Today.AddDays(-5),
            Category = "Housing",
            Description = "Monthly rent",
            Amount = 1200.00m
        });
        Expenses.Add(new ExpenseItem
        {
            Date = DateTime.Today.AddDays(-6),
            Category = "Food",
            Description = "Coffee and pastry",
            Amount = 8.75m
        });

        UpdateSummary();
    }

    private void AddExpense()
    {
        if (!decimal.TryParse(NewAmount, out var amount) || amount <= 0)
        {
            StatusMessage = "Enter a valid amount.";
            return;
        }

        Expenses.Add(new ExpenseItem
        {
            Date = NewDate,
            Category = NewCategory ?? "Other",
            Description = NewDescription.Trim(),
            Amount = amount
        });

        StatusMessage = "Expense added.";
        ClearForm();
        UpdateSummary();
    }

    private bool CanAddExpense()
    {
        return !string.IsNullOrWhiteSpace(NewDescription)
            && !string.IsNullOrWhiteSpace(NewAmount)
            && !string.IsNullOrWhiteSpace(NewCategory);
    }

    private void RemoveSelected()
    {
        if (SelectedExpense is null)
        {
            return;
        }

        Expenses.Remove(SelectedExpense);
        SelectedExpense = null;
        StatusMessage = "Expense removed.";
        UpdateSummary();
    }

    private void ClearForm()
    {
        NewDescription = string.Empty;
        NewCategory = null;
        NewDate = DateTime.Today;
        NewAmount = string.Empty;
    }

    private void UpdateSummary()
    {
        CategoryTotals.Clear();
        var totals = Expenses
            .GroupBy(expense => expense.Category)
            .Select(group => new CategoryTotal
            {
                Category = group.Key,
                Total = group.Sum(item => item.Amount)
            })
            .OrderByDescending(item => item.Total)
            .ToList();

        foreach (var item in totals)
        {
            CategoryTotals.Add(item);
        }

        TotalAmount = Expenses.Sum(item => item.Amount);
    }

    private void RaiseCommandChanges()
    {
        if (AddExpenseCommand is RelayCommand addCommand)
        {
            addCommand.RaiseCanExecuteChanged();
        }

        if (RemoveSelectedCommand is RelayCommand removeCommand)
        {
            removeCommand.RaiseCanExecuteChanged();
        }
    }

    private bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        return true;
    }
}
