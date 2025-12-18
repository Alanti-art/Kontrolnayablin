using System;
using System.Collections.Generic;

namespace KontrolnayaBlin_
{
    class Button : GameObject, IInteractable
    {
        private ITriggerable target;

        public Button(int id, string name, ITriggerable target) : base(id, name)
        {
            this.target = target;
        }

        public string Interact(Player player)
        {
            target.Trigger();
            return $"Кнопка {Name} нажата";
        }

        public override string Info()
        {
            return $"[Кнопка] {Name} (ID:{Id})";
        }
    }
}