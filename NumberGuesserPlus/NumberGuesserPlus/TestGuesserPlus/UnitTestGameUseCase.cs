using NSubstitute;
using NumberGuesserPlus.Core.Business;
using NumberGuesserPlus.Core.Entities;
using NumberGuesserPlus.Core.Services;

namespace TestGuesserPlus
{
    public class GameUseCasesTests
    {
        private IGameRepository _stubRepository;
        private GameUseCases _gameUseCases;

        [SetUp]
        public void Setup()
        {
            _stubRepository = Substitute.For<IGameRepository>();
            _gameUseCases = new GameUseCases(_stubRepository);
        }

        [Test]
        public void Constructor_ShouldInitializeNewGame()
        {
            // Assert
            var game = _gameUseCases.GetCurrentGame();
            Assert.That(game, Is.Not.Null);
            Assert.That(game.DataGame.CurrentLevel, Is.EqualTo(1));
        }

        [Test]
        public async Task SaveGameAsync_ShouldCallRepository()
        {
            // Arrange
            _stubRepository.SaveGameAsync(Arg.Any<GameInfo>()).Returns(Task.CompletedTask);

            // Act
            await _gameUseCases.SaveGameAsync();

            // Assert
            await _stubRepository.Received(1).SaveGameAsync(Arg.Any<GameInfo>());
        }

        [Test]
        public async Task LoadGameAsync_WhenSaveExists_ShouldLoadGame()
        {
            // Arrange
            var savedGame = new GameManager();
            savedGame.MakeGuess(savedGame.DataGame.SecretNumber); // Complete first level

            _stubRepository.LoadGameAsync().Returns(savedGame.DataGame);

            // Act
            await _gameUseCases.LoadGameAsync();

            // Assert
            var currentGame = _gameUseCases.GetCurrentGame();
            Assert.That(currentGame.DataGame.TotalScore, Is.EqualTo(savedGame.DataGame.TotalScore));
            Assert.That(currentGame.DataGame.CurrentLevel, Is.EqualTo(1));
        }

        [Test]
        public async Task LoadGameAsync_WhenNoSaveExists_ShouldKeepCurrentGame()
        {
            // Arrange
            _stubRepository.LoadGameAsync().Returns((GameInfo?)null);
            var originalGame = _gameUseCases.GetCurrentGame();

            // Act
            await _gameUseCases.LoadGameAsync();

            // Assert
            var currentGame = _gameUseCases.GetCurrentGame();
            Assert.That(currentGame, Is.SameAs(originalGame));
        }

        [Test]
        public async Task CanLoadGameAsync_WhenSaveExists_ShouldReturnTrue()
        {
            // Arrange
            _stubRepository.GameSaveExistsAsync().Returns(true);

            // Act
            var result = await _gameUseCases.CanLoadGameAsync();

            // Assert
            Assert.That(result, Is.True);
        }

        [Test]
        public async Task CanLoadGameAsync_WhenNoSaveExists_ShouldReturnFalse()
        {
            // Arrange
            _stubRepository.GameSaveExistsAsync().Returns(false);

            // Act
            var result = await _gameUseCases.CanLoadGameAsync();

            // Assert
            Assert.That(result, Is.False);
        }

        [Test]
        public void EndGame_ShouldEndCurrentGame()
        {
            // Act
            _gameUseCases.EndGame();

            // Assert
            var game = _gameUseCases.GetCurrentGame();
            Assert.That(game.DataGame.IsGameOver, Is.True);
        }

        [Test]
        public void ResetGame_ShouldResetCurrentGame()
        {
            // Arrange


            // Act
            _gameUseCases.ResetGame();

            // Assert
            var game = _gameUseCases.GetCurrentGame();
            Assert.That(game.DataGame.TotalScore, Is.EqualTo(0));
            Assert.That(game.DataGame.CurrentLevel, Is.EqualTo(1));
        }

        [Test]
        public void SecretNumber_ShouldBePrime()
        {
            // Arrange
            var gameManager = new GameManager();
            int secretNumber = gameManager.DataGame.SecretNumber;
            // Act 
            var method = typeof(GameManager).GetMethod("IsPrime", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            Assert.That(method, Is.Not.Null, "La methode IsPrime mefamach");
            var result = method.Invoke(gameManager, new object[] { secretNumber });
            Assert.That(result, Is.Not.Null, "La methode IsPrime raj3et null");
            bool isPrime = (bool)result;

            // Assert
            Assert.That(isPrime, Is.True, $"Le nombre secret mahouch premierr");
        }

        [Test]
        public void SecretNumber_ShouldBeInCorrectRange()
        {
            // Arrange
            var gameManager = new GameManager();
            int currentLevel = gameManager.DataGame.CurrentLevel;
            int expectedMaxRange = currentLevel * 100;

            // Act 
            int secretNumber = gameManager.DataGame.SecretNumber;

            // Assert
            Assert.That(secretNumber, Is.InRange(1, expectedMaxRange),
                $"Le nombre secree 8alat");
        }

        [Test]
        public void IsPrime_ShouldReturnCorrectResults()
        {
            // Arrange
            var gameManager = new GameManager();

            var primeNumbers = new int[] { 2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37, 41, 43, 47 };
            var nonPrimeNumbers = new int[] { 1, 4, 6, 8, 9, 10, 12, 14, 15, 16, 18, 20, 21, 22, 24, 25 };

            // Act & Assert - Vérifier les nombres premiers
            foreach (var prime in primeNumbers)
            {
                bool result = IsPrimePrivate(gameManager, prime);
                Assert.That(result, Is.True, $"{prime} devrait être détecté comme premier");
            }

            // Act & Assert - Vérifier les nombres non-premiers
            foreach (var nonPrime in nonPrimeNumbers)
            {
                bool result = IsPrimePrivate(gameManager, nonPrime);
                Assert.That(result, Is.False, $"{nonPrime} ne devrait PAS être détecté comme premier");
            }
        }

        // Méthode helper pour appeler la méthode privée IsPrime
        private bool IsPrimePrivate(GameManager gameManager, int number)
        {
            var method = typeof(GameManager).GetMethod("IsPrime",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            return (bool)method.Invoke(gameManager, new object[] { number });
        }


    }
}
