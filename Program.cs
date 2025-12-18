using System;

namespace KontrolnayaBlin_
{
    class Program
    {
        static void Main()
        {
            Scene scene = new Scene();
            Player player = new Player(20, true);


            scene.Add(new Door(1, "Вход", false));
            scene.Add(new Door(2, "Секретная", true));
            scene.Add(new Checkpoint(3, "Старт"));
            scene.Add(new Trap(4, "Шипы"));

            Light light = new Light(5, "Лампа");
            scene.Add(light);
            scene.Add(new Button(6, "Выключатель", light));
            scene.Add(new TimedTrap(7, "Таймерная ловушка", 3));


            while (true)
            {

                while(true)
                {
                    Console.WriteLine("1. Все объекты");
                    Console.WriteLine("2. Взаимодействовать");
                    Console.WriteLine("3. Тик (шаг времени)");
                    Console.WriteLine("4. Выход");


                    switch (Console.ReadLine())
                    {
                        case "1": scene.PrintAll(); break;
                        case "2":
                            scene.PrintAll();
                            Console.Write("ID: ");
                            if (int.TryParse(Console.ReadLine(), out int id))
                                scene.Interact(id, player);
                            break;
                        case "3":
                            scene.Tick();
                            Console.WriteLine("Two hours later...");
                            break;
                        case "4": return;
                    }
                }




            }
            
        }
    }
}