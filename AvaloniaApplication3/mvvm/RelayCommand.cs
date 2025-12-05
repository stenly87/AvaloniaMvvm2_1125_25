using System;
using System.Windows.Input;

namespace AvaloniaApplication3.mvvm;

public class RelayCommand : ICommand
{
    // подойдет для варианта, когда команде для выполнения
    // не нужен аргумент из CommandParameter
    private Action action;

    public RelayCommand(Action action)
    {
        this.action = action;
    }

    public bool CanExecute(object? parameter)
    {
        // в случае, если команда не должна блокироваться
        return true;
    }

    public void Execute(object? parameter)
    {
        action();
    }

    public event EventHandler? CanExecuteChanged;
}