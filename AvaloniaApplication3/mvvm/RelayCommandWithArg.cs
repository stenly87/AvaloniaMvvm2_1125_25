using System;
using System.Windows.Input;

namespace AvaloniaApplication3.mvvm;

public class RelayCommandWithArg<T> : ICommand
{
    // в делегате теперь есть один аргумент
    Action<T> action;

    public RelayCommandWithArg(Action<T> action)
    {
        this.action = action;
    }

    public bool CanExecute(object? parameter)
    {
        return true;
    }

    public void Execute(object? parameter)
    {
        if (parameter is T t)
            action(t);
        /* тут я показывал, что команда не выполняется, если в аргумент пришел null или не тот тип данных
        else
            throw new ArgumentException("parameter must be of type " + typeof(T).ToString());
            */
    }

    public event EventHandler? CanExecuteChanged;
}