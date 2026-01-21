using WpfApp1.Models;
using System;
using System.Windows.Input;
using WpfApp1.ViewModels;

namespace WpfApp1.ViewModels;

public class AddWorkoutViewModel : ViewModelBase
{
    private DateTime _date = DateTime.Today;
    private string _title = "Trening";
    private int _minutes = 30;
    private int _caloriesBurned = 250;

    public DateTime Date
    {
        get => _date;
        set { _date = value; OnPropertyChanged(); }
    }

    public string Title
    {
        get => _title;
        set { _title = value; OnPropertyChanged(); }
    }

    public int Minutes
    {
        get => _minutes;
        set { _minutes = value; OnPropertyChanged(); }
    }

    public int CaloriesBurned
    {
        get => _caloriesBurned;
        set { _caloriesBurned = value; OnPropertyChanged(); }
    }

    public WorkoutDraft? Result { get; private set; }

    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    public AddWorkoutViewModel(Action closeWithTrue, Action closeWithFalse)
    {
        SaveCommand = new RelayCommand(() =>
        {
            Result = new WorkoutDraft
            {
                DateTime = Date.Date.Add(DateTime.Now.TimeOfDay),
                Title = string.IsNullOrWhiteSpace(Title) ? "Trening" : Title.Trim(),
                Minutes = Minutes,
                CaloriesBurned = CaloriesBurned
            };
            closeWithTrue();
        });

        CancelCommand = new RelayCommand(() =>
        {
            Result = null;
            closeWithFalse();
        });
    }
}