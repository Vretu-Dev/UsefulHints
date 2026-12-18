namespace UsefulHints.EventHandlers.Items
{
    public static class Hints
    {
        public static void RegisterEvents()
        {
            GrenadeDamage.RegisterEvents();
            ItemTimers.RegisterEvents();
            ItemPickups.RegisterEvents();
        }

        public static void UnregisterEvents()
        {
            GrenadeDamage.UnregisterEvents();
            ItemTimers.UnregisterEvents();
            ItemPickups.UnregisterEvents();
        }
    }
}
