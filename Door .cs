using System;

namespace KontrolnayaBlin_
{
    class Door : GameObject, IInteractable
    {
        private bool needsKey;

        public Door(int id, string name, bool needsKey) : base(id, name)
        {
            this.needsKey = needsKey;
        }

        public string Interact(Player player)
        {
            if (!needsKey || player.HasAccessCard)
                return $"{Name} открыта";
            else
                return $"{Name}: нужен ключ";
        }

        public override string Info()
        {
            return $"[Дверь] {Name} (ID:{Id}) Ключ:{needsKey}";
        }
    }
}