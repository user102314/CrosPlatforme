using NumberGuesserPlus.Core.Entities;
using NumberGuesserPlus.Infrastructure.Repo;

namespace TestGuesserPlus
{
    public class GameRepositoryTests : IDisposable
    {
        private string _testFilePath;
        private GameRepository _repository;

        [SetUp]
        public void Setup()
        {
            
            _repository = new GameRepository(new RepoConfig { Path = Path.GetTempPath()});
            _testFilePath = _repository.FilePath;

            //_testFilePath = Path.Combine(Path.GetTempPath(), $"test_game_save_{Guid.NewGuid()}.json");
            //// Use reflection to set the private filePath field for testing
            //var field = typeof(GameRepository).GetField("_filePath",
            //    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            //field?.SetValue(_repository, _testFilePath);
        }

        [TearDown]
        public void TearDown()
        {
            if (File.Exists(_testFilePath))
            {
                File.Delete(_testFilePath);
            }
        }

        public void Dispose()
        {
            TearDown();
        }

        [Test]
        public async Task SaveGameAsync_ShouldCreateJsonFile()
        {
            // Arrange
            var game = new GameManager();
            game.MakeGuess(game.DataGame.SecretNumber); // Complete first level

            // Act
            await _repository.SaveGameAsync(game.DataGame);

            // Assert
            Assert.That(File.Exists(_testFilePath), Is.True);
        }

        [Test]
        public async Task SaveAndLoadGameAsync_ShouldPreserveGameState()
        {
            // Arrange
            var originalGame = new GameManager();
            originalGame.MakeGuess(originalGame.DataGame.SecretNumber); // Complete level 1
            originalGame.NextLevel(); // Move to level 2

            // Act
            await _repository.SaveGameAsync(originalGame.DataGame);
            var loadedGame = await _repository.LoadGameAsync();

            // Assert
            Assert.That(loadedGame, Is.Not.Null);
            Assert.That(loadedGame.CurrentLevel, Is.EqualTo(2));
            Assert.That(loadedGame.TotalScore, Is.EqualTo(originalGame.DataGame.TotalScore));
            Assert.That(loadedGame.IsLevelCompleted, Is.False);
        }

        [Test]
        public async Task LoadGameAsync_WhenFileDoesNotExist_ShouldReturnNull()
        {
            // Act
            var result = await _repository.LoadGameAsync();

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task LoadGameAsync_WhenFileIsCorrupt_ShouldReturnNull()
        {
            // Arrange
            await File.WriteAllTextAsync(_testFilePath, "invalid json content");

            // Act
            var result = await _repository.LoadGameAsync();

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task GameSaveExistsAsync_WhenFileExists_ShouldReturnTrue()
        {
            // Arrange
            await File.WriteAllTextAsync(_testFilePath, "test content");

            // Act
            var result = await _repository.GameSaveExistsAsync();

            // Assert
            Assert.That(result, Is.True);
        }

        [Test]
        public async Task GameSaveExistsAsync_WhenFileDoesNotExist_ShouldReturnFalse()
        {
            // Act
            var result = await _repository.GameSaveExistsAsync();

            // Assert
            Assert.That(result, Is.False);
        }

        [Test]
        public async Task SaveAndLoadGame_ShouldPreserveState()
        {
            var game = new GameManager();
            await _repository.SaveGameAsync(game.DataGame);  
            var loaded = await _repository.LoadGameAsync();  

            Assert.That(loaded, Is.Not.Null);
        }
    }
}
