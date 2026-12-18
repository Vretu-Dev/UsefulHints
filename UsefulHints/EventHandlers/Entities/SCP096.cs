using LabApi.Events.Arguments.Scp096Events;
using UsefulHints.UI.Bottom;

namespace UsefulHints.EventHandlers.Entities
{
    public static class SCP096
    {
        private const float AlertDuration = 5f;

        public static void RegisterEvents()
        {
            BottomHudManager.Acquire();
            LabApi.Events.Handlers.Scp096Events.AddingTarget += OnScp096AddingTarget;
        }

        public static void UnregisterEvents()
        {
            LabApi.Events.Handlers.Scp096Events.AddingTarget -= OnScp096AddingTarget;
            BottomHudManager.Release();
        }

        private static void OnScp096AddingTarget(Scp096AddingTargetEventArgs ev)
        {
            if (!ev.IsAllowed || !ev.WasLooking || ev.Player == null || ev.Target == null)
                return;

            BottomHudManager.ShowTimedMessage(ev.Target, HudCardId.AlertScp096, UsefulHints.Instance.Config.Scp096LookMessage, AlertDuration);
        }
    }
}
