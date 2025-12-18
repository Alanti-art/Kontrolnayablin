using System;

namespace KontrolnayaBlin_
{
    class Light : GameObject, ITriggerable
    {
        private bool isOn = false;

        public Light(int id, string name) : base(id, name) { }

        public void Trigger()
        {
            isOn = !isOn;
            string status;
            if (isOn)
            {
                status = "включен";
            }
            else
            {
                status = "выключен";
            }
            Console.WriteLine($"{status}");

            Console.WriteLine($"Свет {Name}: {status}");
        }

        public override string Info()
        {
            return $"[Свет] {Name} (ID:{Id}) Вкл:{isOn}";
        }



    }
}