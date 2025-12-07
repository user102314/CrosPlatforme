using NumberGuesserPlus.ViewModels;

namespace NumberGuesserPlus.Views;

public partial class GameView : ContentPage
{
	public GameView()
	{
		InitializeComponent();
		var gameViewModel = MauiProgram.Builder?.Services.BuildServiceProvider().GetService<GameViewModel>();
		if (gameViewModel != null)
		{
			BindingContext = gameViewModel;
        }
    }
}