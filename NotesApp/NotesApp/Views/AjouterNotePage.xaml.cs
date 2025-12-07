using NotesApp.ViewModels;
using Microsoft.Extensions.DependencyInjection; // Nécessaire si vous utilisez la délégation
using Microsoft.Maui.Controls; // Souvent implicite, mais bon à vérifier

namespace NotesApp.Views;

public partial class AjouterNotePage : ContentPage
{
    // Solution 1: Délégation de Constructeur (Recommandée si la page est Routée)
    // Permet au système de routage de trouver un constructeur sans paramètre
    // mais force l'injection derrière.
    public AjouterNotePage() : this(App.Services.GetRequiredService<AjouterNoteViewModel>()) { }


    // Solution 2: Le constructeur principal avec l'injection réelle
    public AjouterNotePage(AjouterNoteViewModel viewModel)
    {
        InitializeComponent();

        // 🛑 CORRECTION CLÉ : Assigner le ViewModel injecté au contexte de données
        this.BindingContext = viewModel;
    }
}