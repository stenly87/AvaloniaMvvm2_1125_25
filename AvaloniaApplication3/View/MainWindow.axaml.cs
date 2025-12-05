using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using AvaloniaApplication3.ViewModel;

namespace AvaloniaApplication3;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        // представим, что мы откуда-то получили объект юзера
        DataContext = new MainWindowViewModel(new User());
    }

    private void ButtonSave_OnClick(object? sender, RoutedEventArgs e)
    {
        // плохая новость, тут нет редактируемого юзера!
        // варианты:
        // 1. использовать команду
        // 2. сделать переадресацию вызова во вьюмодель
        
        // если идем по п. 2:
        var vm = DataContext as MainWindowViewModel;
        if (vm != null)
            vm.SendSave_OnClick();
    }

    private void DoubleTappTextBox(object? sender, TappedEventArgs e)
    {
        var vm = DataContext as MainWindowViewModel;
        if (vm != null)
            vm.SendDoubleTappTextBox(e);
    }
}