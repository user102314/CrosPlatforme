using NumberGuesserPlus.Core.Entities;

namespace TestGuesserPlus
{
    public class GameTest
    {
        private GameManager _game;

        [SetUp]
        public void Setup()
        {
            _game = new GameManager();
        }

        [Test]
        public void NewGame_ShouldInitializeWithLevel1()
        {
            // Assert
            Assert.That(_game.DataGame.CurrentLevel, Is.EqualTo(1));
            Assert.That(_game.DataGame.TotalScore, Is.EqualTo(0));
            Assert.That(_game.DataGame.IsGameOver, Is.False);
            Assert.That(_game.DataGame.SecretNumber, Is.InRange(1, 100));
        }

        [Test]
        [TestCase(1, 100)]  // Level 1
        [TestCase(2, 200)]  // Level 2  
        [TestCase(3, 300)]  // Level 3
        public void InitializeLevel_ShouldSetCorrectRange(int level, int expectedMaxRange)
        {
            // Arrange
            for (int i = 1; i < level; i++)
            {
                _game.DataGame.IsLevelCompleted = true;
                _game.NextLevel();
            }

            var state = _game.GetCurrentState();

            // Assert 
            Assert.That(state.MinRange, Is.EqualTo(1));
            Assert.That(state.MaxRange, Is.EqualTo(expectedMaxRange));
        }

        [Test]
        public void MakeGuess_WithCorrectNumber_ShouldCompleteLevel()
        {
            // Arrange
            int secretNumber = _game.DataGame.SecretNumber;

            // Act
            var result = _game.MakeGuess(secretNumber);

            // Assert
            Assert.That(result.IsCorrect, Is.True);
            Assert.That(_game.DataGame.IsLevelCompleted, Is.True);
            Assert.That(_game.DataGame.TotalScore, Is.GreaterThan(0));
        }

        [Test]
        public void MakeGuess_WithWrongNumber_ShouldDecreaseAttempts()
        {
            // Arrange
            int wrongGuess = _game.DataGame.SecretNumber + 1;
            int initialAttempts = _game.GetCurrentState().RemainingAttempts;

            // Act
            _game.MakeGuess(wrongGuess);

            // Assert
            var state = _game.GetCurrentState();
            Assert.That(state.RemainingAttempts, Is.EqualTo(initialAttempts - 1));
        }

        [Test]
        public void MakeGuess_WithAllWrongAttempts_ShouldEndGame()
        {
            // Arrange
            int wrongGuess = _game.DataGame.SecretNumber + 1;
            var state = _game.GetCurrentState();

            // Act - Use all attempts
            for (int i = 0; i < state.MaxAttempts; i++)
            {
                _game.MakeGuess(wrongGuess);
            }

            // Assert
            Assert.That(_game.DataGame.IsGameOver, Is.True);
        }

        [Test]
        public void NextLevel_AfterCompletedLevel_ShouldIncreaseLevel()
        {
            // Arrange
            _game.MakeGuess(_game.DataGame.SecretNumber); // Complete current level

            // Act
            _game.NextLevel();

            // Assert
            Assert.That(_game.DataGame.CurrentLevel, Is.EqualTo(2));
            Assert.That(_game.DataGame.IsLevelCompleted, Is.False);
        }

        [Test]
        public void NextLevel_WithoutCompletingLevel_ShouldNotIncreaseLevel()
        {
            // Arrange
            int initialLevel = _game.DataGame.CurrentLevel;

            // Act
            _game.NextLevel();

            // Assert
            Assert.That(_game.DataGame.CurrentLevel, Is.EqualTo(initialLevel));
        }

        [Test]
        public void Reset_ShouldResetAllGameState()
        {
            // Arrange
            _game.MakeGuess(_game.DataGame.SecretNumber); // Complete level
            _game.NextLevel(); // Go to level 2
            _game.MakeGuess(_game.DataGame.SecretNumber + 1); // Make wrong guess

            // Act
            _game.Reset();

            // Assert
            Assert.That(_game.DataGame.CurrentLevel, Is.EqualTo(1));
            Assert.That(_game.DataGame.TotalScore, Is.EqualTo(0));
            Assert.That(_game.DataGame.IsGameOver, Is.False);
            Assert.That(_game.DataGame.IsLevelCompleted, Is.False);
        }

        //[Test]
        //public void CalculateScore_ShouldBeHigherWithFewerAttempts()
        //{
        //    // Arrange
        //    var gameQuick = new TestableGame(50);
        //    var gameSlow = new TestableGame(50);

        //    // Act - Quick win vs slow win
        //    gameQuick.MakeGuess(50); // 1st attempt

        //    gameSlow.MakeGuess(1);   // 1st attempt (wrong)
        //    gameSlow.MakeGuess(2);   // 2nd attempt (wrong)  
        //    gameSlow.MakeGuess(50);  // 3rd attempt (correct)

        //    // Assert
        //    Assert.That(gameQuick.TotalScore, Is.GreaterThan(gameSlow.TotalScore));
        //}

        [Test]
        public void EndGame_ShouldSetGameOverAndSaveTime()
        {
            // Act
            _game.EndGame();

            // Assert
            Assert.That(_game.DataGame.IsGameOver, Is.True);
            Assert.That(_game.DataGame.LastSavedAt, Is.Not.Null);
        }
    }
}