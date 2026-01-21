using WpfApp1.ViewModels;
using System.Windows;

namespace WpfApp1.Views;

public partial class AddMealWindow : Window
{
    public AddMealViewModel Vm { get; }

    public AddMealWindow()
    {
        InitializeComponent();

        Vm = new AddMealViewModel(
            closeWithTrue: () => { DialogResult = true; Close(); },
            closeWithFalse: () => { DialogResult = false; Close(); }
        );

        DataContext = Vm;
    }
}