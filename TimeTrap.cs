using static System.Net.Mime.MediaTypeNames;

namespace KontrolnayaBlin_
{
    class TimedTrap : Trap, IUpdatable
    {
        private int delay;
        private bool active = false;

        public TimedTrap(int id, string name, int delay) : base(id, name)
        {
            this.delay = delay;
        }

        public void Update()
        {
            if (delay > 0 && !active)
            {
                delay--;
                if (delay == 0)
                {
                    active = true;
                    Console.WriteLine($"Ловушка {Name} готова!");
                }
            }
        }

        public override string Info()
        {
            string status;
            if (active)
            {
                status = "ГОТОВА >:)";
            }
            else
            {
                status = $"ждет ({delay})";
            }
            return $"[Таймер] {Name} (ID:{Id}) Статус: {status}";
        }

        public new string Interact(Player player)
        {
            if (active)
            {
                player.Hp -= damage;
                return $"Ловушка {Name} бьет! -{damage} HP";
            }
            return $"Ловушка {Name} еще не готова";
        }
    }
}