using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace KontrolnayaBlin_
{
    internal abstract class GameObject
    {
        public int Id { get; }
        public string Name { get; set; }
        public bool IsActive { get; private set; } = true;

        protected GameObject(int id, string name)
        {
            Id = id;
            Name = name;
        }

        protected GameObject(int id, string name, bool isActive) : this(id, name)
        {
            IsActive = isActive;
        }

        public void Enable()
        {
            IsActive = true;
            Console.WriteLine($"Объект {Name} включен");
        }

        public void Disable()
        {
            IsActive = false;
            Console.WriteLine($"Объект {Name} выключен");
        }

        public abstract string Info();
    }
}