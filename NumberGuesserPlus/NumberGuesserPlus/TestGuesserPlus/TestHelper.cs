using NumberGuesserPlus.Core.Entities;

namespace TestGuesserPlus
{
    public class TestableGameManager : GameManager
    {
        private readonly int _fixedSecretNumber;

        public TestableGameManager(int secretNumber) : base()
        {
            _fixedSecretNumber = secretNumber;
            ForceSetSecretNumber(secretNumber);
        }

        public void ForceSetSecretNumber(int number)
        {
            DataGame.SecretNumber = number;
            DataGame.MinRange = 1;
            DataGame.MaxRange = 100;
            DataGame.RemainingAttempts = DataGame.MaxAttempts;
            DataGame.IsLevelCompleted = false;
        }

        private new void InitializeLevel()
        {
            DataGame.MaxAttempts = Math.Max(3, 12 - DataGame.CurrentLevel * 2);
            DataGame.MinRange = 1;
            DataGame.MaxRange = DataGame.CurrentLevel * 100;
            DataGame.RemainingAttempts = DataGame.MaxAttempts;
            DataGame.IsLevelCompleted = false;

            DataGame.SecretNumber = _fixedSecretNumber;
        }
    }
}