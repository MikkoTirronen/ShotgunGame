using System;

namespace ShotgunGame.classes
{
    public class ComputerPlayer : Character, ISpecialMove
    {
        private readonly Random _rand = new();

        public ComputerPlayer(string name) : base(name) { }

        public override string TakeTurn(Character opponent)
        {
            ResetBlock();

            if (Ammo >= 2 && _rand.Next(100) < 20) return SpecialAttack(opponent);

            int choice = _rand.Next(3);
            return choice switch
            {
                0 => Reload(),
                1 => Shoot(opponent),
                2 => Block(),
                _ => $"{Name} hesitates..."
            };
        }

        public string SpecialAttack(Character opponent)
        {
            Ammo -= 2;
            if (!opponent.IsBlocking)
            {
                opponent.IsAlive = false;

                return $"{Name} unleashes a DOUBLE SHOT and defeats {opponent.Name}";
            }
            return $"{opponent.Name} DODGES a DOUBLE SHOT!"; 
        }
    }
}
