namespace KontrolnayaBlin_
{
    class Checkpoint : GameObject, IInteractable
    {
        public Checkpoint(int id, string name) : base(id, name) { }

        public string Interact(Player player)
        {
            player.LastCheckpointId = Id;
            return $"Чекпоинт {Name} сохранен";
        }

        public override string Info() => $"[Чекпоинт] {Name} (ID:{Id})";
    }
}