using SystemLosowania.ViewModels;
using SystemLosowania.Services;

namespace SystemLosowania.View;

public partial class ClassesPage : ContentPage
{
    private readonly ClassesViewModel _vm;

    public ClassesPage(ClassStorageService storage)
    {
        InitializeComponent();
        _vm = new ClassesViewModel(storage);
        BindingContext = _vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadAsync();
    }
}
