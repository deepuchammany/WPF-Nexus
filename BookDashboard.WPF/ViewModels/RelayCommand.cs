using System.Windows.Input;

namespace BookDashboard.WPF.ViewModels;

public class RelayCommand : ICommand
{
    private readonly Action<object?>? _syncExecute;
    private readonly Func<object?, Task>? _asyncExecute;
    private readonly Predicate<object?>? _canExecute;

    public event EventHandler? CanExecuteChanged
    {
        add { CommandManager.RequerySuggested += value; }
        remove { CommandManager.RequerySuggested -= value; }
    }

    public RelayCommand(Action<object?> execute, Predicate<object?>? canExecute = null)
    {
        _syncExecute = execute ?? throw new ArgumentNullException(nameof(execute));
        _canExecute = canExecute;
    }

    public RelayCommand(Func<object?, Task> asyncExecute, Predicate<object?>? canExecute = null)
    {
        _asyncExecute = asyncExecute ?? throw new ArgumentNullException(nameof(asyncExecute));
        _canExecute = canExecute;
    }

    public bool CanExecute(object? parameter) => _canExecute == null || _canExecute(parameter);

    public void Execute(object? parameter)
    {
        if (_syncExecute != null)
        {
            _syncExecute(parameter);
        }
        else if (_asyncExecute != null)
        {
            _ = _asyncExecute(parameter);
        }
    }
}
