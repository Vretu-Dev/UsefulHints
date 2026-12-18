using CustomPlayerEffects;
using InventorySystem.Items;
using LabApi.Events.Arguments.PlayerEvents;
using UsefulHints.UI.Bottom;

namespace UsefulHints.EventHandlers.Items
{
    public static class WarningHints
    {
        private const float WarningDuration = 4f;

        public static void RegisterEvents()
        {
            BottomHudManager.Acquire();
            LabApi.Events.Handlers.PlayerEvents.PickingUpItem += OnPickingUpWarning;
        }

        public static void UnregisterEvents()
        {
            LabApi.Events.Handlers.PlayerEvents.PickingUpItem -= OnPickingUpWarning;
            BottomHudManager.Release();
        }

        private static void OnPickingUpWarning(PlayerPickingUpItemEventArgs ev)
        {
            if (!ev.IsAllowed || ev.Player == null || ev.Pickup == null)
                return;

            if (ev.Pickup.Type == ItemType.SCP207 || ev.Pickup.Type == ItemType.AntiSCP207 || ev.Pickup.Type == ItemType.SCP1853)
            {
                if (ev.Player.HasEffect<Scp207>() && ev.Pickup.Type != ItemType.SCP207)
                    BottomHudManager.ShowTimedMessage(ev.Player, HudCardId.WarningScp207, UsefulHints.Instance.Config.Scp207Warning, WarningDuration);

                if (ev.Player.HasEffect<AntiScp207>() && ev.Pickup.Type != ItemType.AntiSCP207)
                    BottomHudManager.ShowTimedMessage(ev.Player, HudCardId.WarningAntiScp207, UsefulHints.Instance.Config.AntiScp207Warning, WarningDuration);

                if (ev.Player.HasEffect<Scp1853>() && ev.Pickup.Type != ItemType.SCP1853)
                    BottomHudManager.ShowTimedMessage(ev.Player, HudCardId.WarningScp1853, UsefulHints.Instance.Config.Scp1853Warning, WarningDuration);
            }
        }
    }
}
