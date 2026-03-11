
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using SystemLosowania;
using SystemLosowania.Models;
using SystemLosowania.Services;
using SystemLosowania.View;

namespace SystemLosowania.ViewModels;

internal class ClassesViewModel : INotifyPropertyChanged
{
    private readonly ClassStorageService _storage;

    public ObservableCollection<SchoolClass> Classes { get; } = new();

    private SchoolClass? _selectedClass;
    public SchoolClass? SelectedClass
    {
        get => _selectedClass;
        set { _selectedClass = value; OnPropertyChanged(); }
    }

    private string _newClassName = "";
    public string NewClassName
    {
        get => _newClassName;
        set { _newClassName = value; OnPropertyChanged(); }
    }

    public Command LoadCommand { get; }
    public Command AddClassCommand { get; }
    public Command DeleteClassCommand { get; }
    public Command OpenStudentsCommand { get; }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ClassesViewModel(ClassStorageService storage)
    {
        _storage = storage;

        LoadCommand = new Command(async () => await LoadAsync());
        AddClassCommand = new Command(async () => await AddClassAsync());
        DeleteClassCommand = new Command(async () => await DeleteSelectedAsync(), () => SelectedClass != null);
        OpenStudentsCommand = new Command(async () => await OpenStudentsAsync(), () => SelectedClass != null);
    }

    public async Task LoadAsync()
    {
        var list = await _storage.LoadAsync();
        Classes.Clear();
        foreach (var c in list) Classes.Add(c);
    }

    private async Task AddClassAsync()
    {
        var name = (NewClassName ?? "").Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            await App.Current!.MainPage!.DisplayAlert("Błąd", "Podaj nazwę klasy.", "OK");
            return;
        }

        if (Classes.Any(c => string.Equals(c.ClassName, name, StringComparison.OrdinalIgnoreCase)))
        {
            await App.Current!.MainPage!.DisplayAlert("Błąd", "Taka klasa już istnieje.", "OK");
            return;
        }

        Classes.Add(new SchoolClass { ClassName = name });
        NewClassName = "";

        await _storage.SaveAsync(Classes.ToList());
    }

    private async Task DeleteSelectedAsync()
    {
        if (SelectedClass == null) return;

        bool ok = await App.Current!.MainPage!.DisplayAlert(
            "Usuń klasę",
            $"Usunąć klasę '{SelectedClass.ClassName}'?",
            "Tak", "Nie");

        if (!ok) return;

        Classes.Remove(SelectedClass);
        SelectedClass = null;

        await _storage.SaveAsync(Classes.ToList());
    }

    private async Task OpenStudentsAsync()
    {
        if (SelectedClass == null) return;

       
        await Shell.Current.GoToAsync(nameof(View.StudentsPage), new Dictionary<string, object>
        {
            ["SchoolClass"] = SelectedClass
        });
    }

    private void OnPropertyChanged([CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        DeleteClassCommand.ChangeCanExecute();
        OpenStudentsCommand.ChangeCanExecute();
    }
}
