using NotesApp.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Controls;

namespace NotesApp.Views;

public partial class VoirNotesPage : ContentPage
{
    // Constructeur sans paramètre pour la compatibilité Shell
    public VoirNotesPage() : this(App.Services.GetRequiredService<VoirNotesViewModel>()) { }

    // Constructeur principal pour l'injection
    public VoirNotesPage(VoirNotesViewModel viewModel)
    {
        InitializeComponent();

        // 🛑 CORRECTION CLÉ A : Assigner le ViewModel injecté
        this.BindingContext = viewModel;
    }

    // 🛑 CORRECTION CLÉ B : Charger les notes lorsque la page apparaît
    protected override void OnAppearing()
    {
        base.OnAppearing();

        // Lancer la commande de chargement (seulement si elle n'est pas déjà en cours ou n'a pas déjà été exécutée si c'est nécessaire)
        // L'utilisation de .Execute(null) est la méthode standard pour déclencher une ICommand/AsyncRelayCommand
        (this.BindingContext as VoirNotesViewModel)?.ChargerNotesCommand.Execute(null);
    }
}