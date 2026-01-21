using System;
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using WpfApp1.Commands;
using WpfApp1.Models;
using WpfApp1.Services;
using WpfApp1.ViewModels;
using WpfApp1.Views;

namespace WpfApp1.ViewModels;

public class MainViewModel : ViewModelBase
{
    private readonly LogService _logService = new();
    private CancellationTokenSource? _loadCts;

    private DateTime _selectedDate = DateTime.Today;
    private EntryListItem? _selectedEntry;

    public DateTime SelectedDate
    {
        get => _selectedDate;
        set
        {
            if (_selectedDate.Date == value.Date) return;
            _selectedDate = value.Date;
            OnPropertyChanged();
            _ = LoadEntriesAsync(); // fire-and-forget, ale async w środku
        }
    }

    public ObservableCollection<EntryListItem> Entries { get; } = new();

    public EntryListItem? SelectedEntry
    {
        get => _selectedEntry;
        set
        {
            _selectedEntry = value;
            OnPropertyChanged();
            (DeleteEntryCommand as AsyncRelayCommand)?.RaiseCanExecuteChanged();
        }
    }

    public ICommand AddMealCommand { get; }
    public ICommand AddWorkoutCommand { get; }
    public ICommand DeleteEntryCommand { get; }

    public MainViewModel()
    {
        AddMealCommand = new AsyncRelayCommand(AddMealAsync);
        AddWorkoutCommand = new AsyncRelayCommand(AddWorkoutAsync);
        DeleteEntryCommand = new AsyncRelayCommand(DeleteSelectedAsync, () => SelectedEntry != null);

        _ = LoadEntriesAsync();
    }

    private async Task LoadEntriesAsync()
    {
        _loadCts?.Cancel();
        _loadCts = new CancellationTokenSource();
        var ct = _loadCts.Token;

        try
        {
            var items = await _logService.GetEntriesForDayAsync(SelectedDate, ct);

            Application.Current.Dispatcher.Invoke(() =>
            {
                Entries.Clear();
                foreach (var i in items) Entries.Add(i);
            });
        }
        catch (OperationCanceledException)
        {
            // ok
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Błąd wczytywania danych: {ex.Message}");
        }
    }

    private async Task AddMealAsync()
    {
        var win = new AddMealWindow { Owner = Application.Current.MainWindow };

        if (win.ShowDialog() == true && win.Vm.Result != null)
        {
            try
            {
                await _logService.AddMealDraftAsync(win.Vm.Result, CancellationToken.None);
                await LoadEntriesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd zapisu posiłku: {ex.Message}");
            }
        }
    }

    private async Task AddWorkoutAsync()
    {
        var win = new AddWorkoutWindow { Owner = Application.Current.MainWindow };

        if (win.ShowDialog() == true && win.Vm.Result != null)
        {
            try
            {
                await _logService.AddWorkoutDraftAsync(win.Vm.Result, CancellationToken.None);
                await LoadEntriesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd zapisu treningu: {ex.Message}");
            }
        }
    }

    private async Task DeleteSelectedAsync()
    {
        if (SelectedEntry is null) return;

        try
        {
            await _logService.DeleteEntryAsync(SelectedEntry, SelectedDate, CancellationToken.None);
            SelectedEntry = null;
            await LoadEntriesAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Błąd usuwania: {ex.Message}");
        }
    }
}