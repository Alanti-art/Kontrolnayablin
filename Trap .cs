using System;

namespace KontrolnayaBlin_
{
    class Trap : GameObject, IInteractable, IDamageable
    {
        protected int damage = 20;

        public Trap(int id, string name) : base(id, name) { }

        public string Interact(Player player)
        {
            player.Hp -= damage;
            return $"Ловушка {Name}! -{damage} HP";
        }

        public void ApplyDamage(int amount)
        {
            Disable();
            Console.WriteLine($"Ловушка {Name} сломана");
        }

        public override string Info() => $"[Ловушка] {Name} (ID:{Id}) Урон:{damage}";
    }
}