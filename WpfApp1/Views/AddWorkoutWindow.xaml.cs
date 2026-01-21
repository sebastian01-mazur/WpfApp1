using WpfApp1.ViewModels;
using System.Windows;

namespace WpfApp1.Views;

public partial class AddWorkoutWindow : Window
{
    public AddWorkoutViewModel Vm { get; }

    public AddWorkoutWindow()
    {
        InitializeComponent();

        Vm = new AddWorkoutViewModel(
            closeWithTrue: () => { DialogResult = true; Close(); },
            closeWithFalse: () => { DialogResult = false; Close(); }
        );

        DataContext = Vm;
    }
}
