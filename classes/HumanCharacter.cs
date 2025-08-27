namespace ShotgunGame.classes
{
    public class HumanPlayer : Character
    {
        public HumanPlayer(string name) : base(name) { }

        // Console / GUI overload
        public string TakeTurn(Character opponent, string move)
        {
            ResetBlock();

            return move.ToLower() switch
            {
                "shoot" => Shoot(opponent),
                "reload" => Reload(),
                "block" => Block(),
                _ => $"{Name} wastes a turn..."
            };
        }

        public override string TakeTurn(Character opponent)
        {
            ResetBlock();
            Console.WriteLine("Choose move: [reload / shoot / block]");
            string? move = Console.ReadLine()?.ToLower();
            return TakeTurn(opponent, move ?? "");
        }
    }
}
