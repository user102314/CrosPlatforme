using NumberGuesserPlus.Core.Entities;
using NumberGuesserPlus.Core.Services;

namespace NumberGuesserPlus.Core.Business
{
    public class GameUseCases
    {
        private readonly IGameRepository _gameRepository;
        private GameManager _currentGame;

        public GameUseCases(IGameRepository gameRepository)
        {
            _gameRepository = gameRepository;
            _currentGame = new GameManager();
        }

        public GameManager GetCurrentGame() => _currentGame;

        

        public void EndGame()
        {
            _currentGame.EndGame();
        }

        public void ResetGame()
        {
            _currentGame.Reset();
        }

        public async Task SaveGameAsync()
        {
            await _gameRepository.SaveGameAsync(_currentGame.DataGame);
        }

        public async Task LoadGameAsync()
        {
            var savedGame = await _gameRepository.LoadGameAsync();
            if (savedGame != null)
            {
                _currentGame.DataGame = savedGame;
            }
        }

        public async Task<bool> CanLoadGameAsync()
        {
            return await _gameRepository.GameSaveExistsAsync();
        }
    }
}
