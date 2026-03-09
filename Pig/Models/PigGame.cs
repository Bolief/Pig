namespace Pig.Models
{
    public class PigGame
    {
        public int Player1Score { get; set; }
        public int Player2Score { get; set; }
        public int TurnTotal { get; set; }
        public int Die { get; set; }
        public int CurrentPlayer { get; set; } = 1;
        public string Winner { get; set; } = "";
        public bool GameOver { get; set; }

        public void NewGame()
        {
            Player1Score = 0;
            Player2Score = 0;
            TurnTotal = 0;
            Die = 0;
            CurrentPlayer = 1;
            Winner = "";
            GameOver = false;
        }

        public void SwitchTurn()
        {
            TurnTotal = 0;
            CurrentPlayer = CurrentPlayer == 1 ? 2 : 1;
        }
    }
}