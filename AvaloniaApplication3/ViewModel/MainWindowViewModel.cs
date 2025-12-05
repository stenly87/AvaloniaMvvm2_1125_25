using Avalonia.Input;
using AvaloniaApplication3.mvvm;

namespace AvaloniaApplication3.ViewModel;

public class MainWindowViewModel : BaseVM
{
    private User _user;

    public string Name
    {
        get => _user.Name;
        set
        {
            _user.Name = value;
            // сигнал в интерфейс о том, что значение свойства изменилось
            OnPropertyChanged();
            // вызов события в команде на возможность выполнения
            TestCanExecute.RaiseCanExecuteChanged();
        }
    }
    
    // пример самой простой команды: без аргумента, всегда выполняется
    public RelayCommand RemoveUser { get; }
    
    // пример команды с аргументом, всегда выполняется, но требует наличие CommandParameter
    public RelayCommandWithArg<string> SendUser { get; }

    // пример команды с проверкой на возможность выполнения
    public RelayCommandCanExecute  TestCanExecute { get; }
    public MainWindowViewModel(User user)
    {
        _user = user;
        // варианты инициализации команды:
        // 1. через существующий метод
        //RemoveUser = new(RemoveUserAction);
        // 2. через лямбда-выражение
        RemoveUser = new(() =>
        {
            ;
            // код удаления пользователя            
        });

        SendUser = new(SendUserAction);

        // пример реализации команды через 2 лямбда-выражения
        TestCanExecute = new(() =>
        {
            // тут код выполнения команды
            ;
        }, () =>
        {
            return !string.IsNullOrEmpty(Name);
        });
    }

    void SendUserAction(string arg)
    {
        ;
    }

    // метод создан для использования по команде RemoveUser
    void RemoveUserAction()
    {
        // код удаления пользователя
    }

    public void SendSave_OnClick()
    {
        // ok, 2 способ работает, тут есть доступ к редактируемым объектам в привязке
    }

    public void SendDoubleTappTextBox(TappedEventArgs tappedEventArgs)
    {
        
    }
}

public class User
{
    public string Name { get; set; }
}