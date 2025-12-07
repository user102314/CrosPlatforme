using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NumberGuesserPlus.Core.Business;

namespace NumberGuesserPlus.ViewModels
{
    public partial class GameViewModel : ObservableObject
    {
        private readonly GameUseCases? _gameUseCases;

        //[ObservableProperty]
        private int currentLevel;

        //[ObservableProperty]
        private int totalScore;

        //[ObservableProperty]
        private string rangeText = "1-100";

        //[ObservableProperty]
        private string attemptsText = "10/10";

        //[ObservableProperty]
        private string gameMessage = "Devinez le nombre entre 1 et 100 !";

        //[ObservableProperty]
        private Color messageColor = Colors.Black;

        //[ObservableProperty]
        private string currentGuess;

        //[ObservableProperty]
        private bool canMakeGuess = true;

        //[ObservableProperty]
        private bool canGoToNextLevel = false;

        //[ObservableProperty]
        private bool canLoadGame;

        #region Properties
        public int CurrentLevel
        {
            get => currentLevel;
            set => SetProperty(ref currentLevel, value);
        }
        public int TotalScore
        {
            get => totalScore;
            set => SetProperty(ref totalScore, value);
        }
        public string RangeText
        {
            get => rangeText;
            set => SetProperty(ref rangeText, value);
        }
        public string AttemptsText
        {
            get => attemptsText;
            set => SetProperty(ref attemptsText, value);
        }
        public string GameMessage
        {
            get => gameMessage;
            set => SetProperty(ref gameMessage, value);
        }
        public Color MessageColor
        {
            get => messageColor;
            set => SetProperty(ref messageColor, value);
        }
        public string CurrentGuess
        {
            get => currentGuess;
            set
            {
                if (value != null && value.Length > 0)
                {
                    SetProperty(ref currentGuess, value);
                    //MakeGuess();
                }
            }
        }
        public bool CanMakeGuess
        {
            get => canMakeGuess;
            set => SetProperty(ref canMakeGuess, value);
        }
        public bool CanGoToNextLevel
        {
            get => canGoToNextLevel;
            set => SetProperty(ref canGoToNextLevel, value);
        }
        public bool CanLoadGame
        {
            get => canLoadGame;
            set => SetProperty(ref canLoadGame, value);
        }

        #endregion

        public GameViewModel(GameUseCases? gameUseCases)
        {
            _gameUseCases = gameUseCases;
            UpdateGameState();
            _ = CheckLoadAvailability();
        }

        [RelayCommand]
        private void MakeGuess()
        {
            if (string.IsNullOrWhiteSpace(CurrentGuess) || !int.TryParse(CurrentGuess, out int guess))
            {
                GameMessage = "Veuillez entrer un nombre valide !";
                MessageColor = Colors.Red;
                return;
            }

            var game = _gameUseCases.GetCurrentGame();
            var result = game.MakeGuess(guess);

            GameMessage = result.Message;
            MessageColor = result.IsCorrect ? Colors.Green : Colors.Red;

            UpdateGameState();

            if (result.GameOver || result.IsCorrect)
            {
                CanMakeGuess = false;
                CanGoToNextLevel = result.IsCorrect;
            }

            CurrentGuess = string.Empty;
        }

        [RelayCommand]
        private void NextLevel()
        {
            _gameUseCases.GetCurrentGame().NextLevel();
            UpdateGameState();
            CanMakeGuess = true;
            CanGoToNextLevel = false;
            GameMessage = $"Niveau {CurrentLevel} : Devinez le nombre entre {RangeText} !";
            MessageColor = Colors.Black;
        }

        [RelayCommand]
        private void ResetGame()
        {
            _gameUseCases.ResetGame();
            UpdateGameState();
            CanMakeGuess = true;
            CanGoToNextLevel = false;
            GameMessage = "Nouvelle partie ! Devinez le nombre entre 1 et 100 !";
            MessageColor = Colors.Black;
        }

        [RelayCommand]
        private void EndGame()
        {
            _gameUseCases.EndGame();
            UpdateGameState();
            CanMakeGuess = false;
            GameMessage = "Partie terminée ! Votre score final : " + TotalScore;
            MessageColor = Colors.Blue;
        }

        [RelayCommand]
        private async Task SaveGame()
        {
            try
            {
                await _gameUseCases.SaveGameAsync();
                GameMessage = "Partie sauvegardée avec succès !";
                MessageColor = Colors.Green;
                await CheckLoadAvailability();
            }
            catch (Exception ex)
            {
                GameMessage = $"Erreur sauvegarde : {ex.Message}";
                MessageColor = Colors.Red;
            }
        }

        [RelayCommand]
        private async Task LoadGame()
        {
            try
            {
                await _gameUseCases.LoadGameAsync();
                UpdateGameState();
                GameMessage = "Partie chargée avec succès !";
                MessageColor = Colors.Green;

                var game = _gameUseCases.GetCurrentGame();
                if (game.DataGame.IsGameOver)
                {
                    CanMakeGuess = false;
                    GameMessage = "Partie terminée - Score final : " + TotalScore;
                }
                else if (game.DataGame.IsLevelCompleted)
                {
                    CanMakeGuess = false;
                    CanGoToNextLevel = true;
                    GameMessage = "Niveau terminé ! Passez au niveau suivant.";
                }
                else
                {
                    CanMakeGuess = true;
                    GameMessage = $"Partie chargée - Niveau {CurrentLevel} : Devinez entre {RangeText}";
                }
            }
            catch (Exception ex)
            {
                GameMessage = $"Erreur chargement : {ex.Message}";
                MessageColor = Colors.Red;
            }
        }

        [RelayCommand]
        private async Task CheckLoadAvailability()
        {
            CanLoadGame = await _gameUseCases.CanLoadGameAsync();
        }

        private void UpdateGameState()
        {
            var game = _gameUseCases.GetCurrentGame();
            var state = game.GetCurrentState();

            CurrentLevel = state.Level;
            TotalScore = state.Score;
            RangeText = $"{state.MinRange}-{state.MaxRange}";
            AttemptsText = $"{state.RemainingAttempts}/{state.MaxAttempts}";
        }

    }
}
