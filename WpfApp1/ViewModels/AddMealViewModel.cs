using WpfApp1.Models;
using System;
using System.Windows;
using System.Windows.Input;
using WpfApp1.ViewModels;

namespace WpfApp1.ViewModels;

public class AddMealViewModel : ViewModelBase
{
    private DateTime _date = DateTime.Today;
    private string _title = "Posiłek";
    private int _calories = 0;
    private string _details = "";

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

    public int Calories
    {
        get => _calories;
        set { _calories = value; OnPropertyChanged(); }
    }

    public string Details
    {
        get => _details;
        set { _details = value; OnPropertyChanged(); }
    }

    public MealDraft? Result { get; private set; }

    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    public AddMealViewModel(Action closeWithTrue, Action closeWithFalse)
    {
        SaveCommand = new RelayCommand(() =>
        {
            Result = new MealDraft
            {
                DateTime = Date.Date.Add(DateTime.Now.TimeOfDay),
                Title = string.IsNullOrWhiteSpace(Title) ? "Posiłek" : Title.Trim(),
                Calories = Calories,
                Details = Details?.Trim() ?? ""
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