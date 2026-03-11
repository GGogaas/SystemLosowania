using SystemLosowania.Models;
using SystemLosowania.Services;
using SystemLosowania.ViewModels;

namespace SystemLosowania.View;

[QueryProperty(nameof(SchoolClass), "SchoolClass")]
public partial class StudentsPage : ContentPage
{
    private readonly ClassStorageService _storage;
    private readonly RandomPickerService _picker;

    public StudentsPage(ClassStorageService storage, RandomPickerService picker)
    {
        InitializeComponent();
        _storage = storage;
        _picker = picker;
    }

    private SchoolClass? _schoolClass;
    public SchoolClass? SchoolClass
    {
        get => _schoolClass;
        set
        {
            _schoolClass = value;
            if (_schoolClass != null)
                BindingContext = new StudentsViewModel(_storage, _picker, _schoolClass);
        }
    }
}
