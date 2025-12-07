namespace NumberGuesserPlus.Core.Entities
{
    public class GameInfo
    {
        public int CurrentLevel { get; set; } = 1;
        public int TotalScore { get; set; } = 0;
        public int SecretNumber { get; set; }
        public int RemainingAttempts { get; set; }
        public int MaxAttempts { get;  set; }
        public int MinRange { get; set; }
        public int MaxRange { get; set; }
        public bool IsGameOver { get; set; }
        public bool IsLevelCompleted { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastSavedAt { get; set; }
    }
}
