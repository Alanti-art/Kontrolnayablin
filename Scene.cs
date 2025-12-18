namespace KontrolnayaBlin_
{
    class Scene
    {
        private List<GameObject> objects = new List<GameObject>();

        public void Add(GameObject obj) => objects.Add(obj);

        public void PrintAll()
        {
            Console.WriteLine("Все объекты:");
            for (int i = 0; i < objects.Count; i++)
                Console.WriteLine(objects[i].Info());
        }

        public void PrintInteractable()
        {
            Console.WriteLine("Интерактивные объекты:");
            for (int i = 0; i < objects.Count; i++)
                if (objects[i] is IInteractable)
                    Console.WriteLine(objects[i].Info());
        }

        public void Interact(int id, Player player)
        {
            var obj = objects.Find(o => o.Id == id);
            if (obj is IInteractable interactable)
                Console.WriteLine(interactable.Interact(player));
            else
                Console.WriteLine("Объект не интерактивный");
        }

        public void ToggleObject(int id, bool enable)
        {
            var obj = objects.Find(o => o.Id == id);
            if (obj != null)
            {
                if (enable) obj.Enable();
                else obj.Disable();

                if (enable)
                    Console.WriteLine($"Объект {obj.Name} включен");
                else
                    Console.WriteLine($"Объект {obj.Name} выключен");
            }
        }

        public void Tick()
        {
            for (int i = 0; i < objects.Count; i++)
            {
                if (objects[i] is IUpdatable updatable)
                    updatable.Update();
            }
        }
    }
}