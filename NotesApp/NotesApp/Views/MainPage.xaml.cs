// Fichier : NotesApp/Views/MainPage.xaml.cs

using NotesApp.ViewModels;
using Microsoft.Extensions.DependencyInjection; // Toujours nécessaire pour GetRequiredService

namespace NotesApp.Views;

public partial class MainPage : ContentPage
{
   
    public MainPage() : this(App.Services.GetRequiredService<MainViewModel>()) { }

    // 2. Constructeur avec injection (le constructeur principal)
    public MainPage(MainViewModel viewModel)
    {
        InitializeComponent();

        this.BindingContext = viewModel;
    }
}