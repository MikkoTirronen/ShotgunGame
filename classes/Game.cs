namespace ShotgunGame.classes
{
    public class Game
    {
        private Character human;
        private Character computer;
        public string Log { get; private set; } = "";

        public Game()
        {
            human = new HumanPlayer("You");
            computer = new ComputerPlayer("Computer");
        }

        private void AppendLog(string message) => Log += message + "\r\n";

        public void PlayerMove(string move)
        {
            if (!human.IsAlive || !computer.IsAlive) return;

            human.ResetBlock();
            computer.ResetBlock();

            AppendLog(((HumanPlayer)human).TakeTurn(computer, move));
            if (!computer.IsAlive) { AppendLog("You Win!"); return; }

            AppendLog(computer.TakeTurn(human));
            if (!human.IsAlive) { AppendLog("Computer Wins!"); return; }

            AppendLog($"Your Ammo: {human.Ammo} | Computer Ammo: {computer.Ammo}");
        }

        public void Reset()
        {
            human = new HumanPlayer("You");
            computer = new ComputerPlayer("Computer");
            Log = "";
        }
    }
}
