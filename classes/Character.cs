namespace ShotgunGame.classes
{
    public abstract class Character
    {
        public string Name { get; set; }
        public int Ammo { get; set; }
        public bool IsAlive { get; set; } = true;
        public bool IsBlocking { get; set; } = false;

        public Character(string name) => Name = name;

        public abstract string TakeTurn(Character opponent);

        public string Shoot(Character opponent)
        {
            if (Ammo <= 0) return $"{Name} tried to shoot but has no ammo!";
            Ammo--;
            if (!opponent.IsBlocking)
            {
                opponent.IsAlive = false;
                return $"{Name} shoots and defeats {opponent.Name}!";
            }
            return $"{Name} shoots, but {opponent.Name} blocks the attack!";
        }

        public string Reload()
        {
            Ammo++;
            return $"{Name} reloads.";
        }

        public string Block()
        {
            IsBlocking = true;
            return $"{Name} blocks.";
        }

        public void ResetBlock() => IsBlocking = false;
    }

    public interface ISpecialMove
    {
        string SpecialAttack(Character opponent);
    }
}
