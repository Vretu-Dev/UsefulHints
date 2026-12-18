using CustomPlayerEffects;
using InventorySystem.Items;
using InventorySystem.Items.ThrowableProjectiles;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.Arguments.ServerEvents;
using UsefulHints.UI.Bottom;

namespace UsefulHints.EventHandlers.Items
{
    public static class ItemTimers
    {
        public static void RegisterEvents()
        {
            BottomHudManager.Acquire();
            LabApi.Events.Handlers.PlayerEvents.UsedItem += OnUsedItem;
            LabApi.Events.Handlers.PlayerEvents.ChangedItem += OnChangedItem;
            LabApi.Events.Handlers.PlayerEvents.InteractingDoor += OnInteractingDoor;
            LabApi.Events.Handlers.ServerEvents.ProjectileExploding += OnProjectileExploding;
        }

        public static void UnregisterEvents()
        {
            LabApi.Events.Handlers.PlayerEvents.UsedItem -= OnUsedItem;
            LabApi.Events.Handlers.PlayerEvents.ChangedItem -= OnChangedItem;
            LabApi.Events.Handlers.PlayerEvents.InteractingDoor -= OnInteractingDoor;
            LabApi.Events.Handlers.ServerEvents.ProjectileExploding -= OnProjectileExploding;
            BottomHudManager.Release();
        }

        private static void OnUsedItem(PlayerUsedItemEventArgs ev)
        {
            if (ev.Player == null || ev.UsableItem == null)
                return;

            if (ev.UsableItem.Type == ItemType.SCP1576)
            {
                BottomHudManager.StartTimer(
                    ev.Player,
                    HudCardId.TimerScp1576,
                    30f,
                    UsefulHints.Instance.Config.Scp1576TimeLeftMessage,
                    requireAlive: true,
                    isEffectActive: p => p.HasEffect<Scp1576>());
            }
            else if (ev.UsableItem.Type == ItemType.SCP268)
            {
                BottomHudManager.StartTimer(
                    ev.Player,
                    HudCardId.TimerScp268,
                    15f,
                    UsefulHints.Instance.Config.Scp268TimeLeftMessage,
                    requireAlive: true,
                    isEffectActive: p => p.HasEffect<Invisible>());
            }
        }

        private static void OnChangedItem(PlayerChangedItemEventArgs ev)
        {
            if (ev.Player == null)
                return;

            BottomHudManager.StopCard(ev.Player, HudCardId.TimerScp1576);
            BottomHudManager.StopCard(ev.Player, HudCardId.TimerScp268);
        }

        private static void OnInteractingDoor(PlayerInteractingDoorEventArgs ev)
        {
            if (!ev.IsAllowed || ev.Player == null)
                return;

            BottomHudManager.StopCard(ev.Player, HudCardId.TimerScp268);
        }

        private static void OnProjectileExploding(ProjectileExplodingEventArgs ev)
        {
            if (!ev.IsAllowed || ev.TimedGrenade == null || ev.Player == null)
                return;

            if (ev.TimedGrenade.Base is Scp2176Projectile)
            {
                BottomHudManager.StartTimer(
                    ev.Player,
                    HudCardId.TimerScp2176,
                    13f,
                    UsefulHints.Instance.Config.Scp2176TimeLeftMessage,
                    requireAlive: false);
            }
        }
    }
}
