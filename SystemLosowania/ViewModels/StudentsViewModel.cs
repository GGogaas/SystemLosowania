
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using SystemLosowania;
using SystemLosowania.Models;
using SystemLosowania.Services;

namespace SystemLosowania.ViewModels;

internal class StudentsViewModel : INotifyPropertyChanged
{
    private readonly ClassStorageService _storage;
    private readonly RandomPickerService _picker;

    public SchoolClass SchoolClass { get; private set; }

    public ObservableCollection<Student> Students { get; } = new();

    private string _newStudentName = "";
    public string NewStudentName
    {
        get => _newStudentName;
        set { _newStudentName = value; OnPropertyChanged(); }
    }

    private string _pickedStudent = "—";
    public string PickedStudent
    {
        get => _pickedStudent;
        set { _pickedStudent = value; OnPropertyChanged(); }
    }

    public Command AddStudentCommand { get; }
    public Command DeleteStudentCommand { get; }
    public Command PickRandomCommand { get; }
    public Command RenameStudentCommand { get; }

    public event PropertyChangedEventHandler? PropertyChanged;

    public StudentsViewModel(ClassStorageService storage, RandomPickerService picker, SchoolClass schoolClass)
    {
        _storage = storage;
        _picker = picker;
        SchoolClass = schoolClass;

        
        _picker.EnsureDailyLuckyNumber(SchoolClass);

        foreach (var s in schoolClass.Students)
            Students.Add(s);

        AddStudentCommand = new Command(async () => await AddStudentAsync());
        DeleteStudentCommand = new Command<Student>(async (s) => await DeleteStudentAsync(s));
        RenameStudentCommand = new Command<Student>(async (s) => await RenameStudentAsync(s));
        PickRandomCommand = new Command(() => PickRandom());
    }

    private async Task AddStudentAsync()
    {
        var name = (NewStudentName ?? "").Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            await App.Current!.MainPage!.DisplayAlert("Błąd", "Podaj imię i nazwisko.", "OK");
            return;
        }

        Students.Add(new Student(name));
        NewStudentName = "";

        await PersistAsync();
    }

    private async Task DeleteStudentAsync(Student? student)
    {
        if (student == null) return;
        Students.Remove(student);
        await PersistAsync();
    }

    private async Task RenameStudentAsync(Student? student)
    {
        if (student == null) return;

        string? newName = await App.Current!.MainPage!.DisplayPromptAsync(
            "Edytuj ucznia",
            "Nowa nazwa:",
            initialValue: student.Name);

        if (newName == null) return;
        newName = newName.Trim();
        if (string.IsNullOrWhiteSpace(newName)) return;

        student.Name = newName;

        
        var idx = Students.IndexOf(student);
        Students.RemoveAt(idx);
        Students.Insert(idx, student);

        await PersistAsync();
    }

    private bool _isPicking = false;

    private async void PickRandom()
    {
        if (_isPicking) return;
        _isPicking = true;

        SchoolClass.Students = Students.ToList();
        var picked = _picker.PickRandomStudent(SchoolClass);

        var pool = Students.Where(s => s.IsPresent).ToList();
        if (pool.Count > 0)
        {
            var rand = new Random();
            for (int i = 0; i < 15; i++)
            {
                PickedStudent = pool[rand.Next(pool.Count)].Name;
                await Task.Delay(30 + i * 15); 
            }
        }

        PickedStudent = picked?.Name ?? "Brak dostępnych uczniów";
        _isPicking = false;
        await PersistAsync();
    }


    private async Task PersistAsync()
    {
        var all = await _storage.LoadAsync();

        var existing = all.FirstOrDefault(c =>
            string.Equals(c.ClassName, SchoolClass.ClassName, StringComparison.OrdinalIgnoreCase));

        if (existing == null)
        {
            existing = new SchoolClass { ClassName = SchoolClass.ClassName };
            all.Add(existing);
        }

        existing.Students = Students.ToList();

        
        existing.LuckyNumber = SchoolClass.LuckyNumber;
        existing.LuckyNumberDate = SchoolClass.LuckyNumberDate;

        await _storage.SaveAsync(all);
    }

    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
