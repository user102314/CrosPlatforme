namespace NumberGuesserPlus.Core.Entities
{
    public class GameState
    {
        public int Level { get; set; }
        public int Score { get; set; }
        public int MinRange { get; set; }
        public int MaxRange { get; set; }
        public int RemainingAttempts { get; set; }
        public int MaxAttempts { get; set; }
    }
}
