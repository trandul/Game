namespace Game.Models
{
    public class GameResult
    {
        public bool IsWinner { get; }
        public int AttemptsUsed { get; }
        public int TargetNumber { get; }

        public GameResult(bool isWinner, int attemptsUsed, int targetNumber)
        {
            IsWinner = isWinner;
            AttemptsUsed = attemptsUsed;
            TargetNumber = targetNumber;
        }
    }
}
