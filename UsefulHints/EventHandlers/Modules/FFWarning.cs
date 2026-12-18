using LabApi.Events.Arguments.PlayerEvents;
using PlayerRoles;
using UsefulHints.UI.Bottom;

namespace UsefulHints.EventHandlers.Modules
{
    public static class FFWarning
    {
        public static void RegisterEvents()
        {
            BottomHudManager.Acquire();
            LabApi.Events.Handlers.PlayerEvents.Hurting += OnHurting;
        }

        public static void UnregisterEvents()
        {
            LabApi.Events.Handlers.PlayerEvents.Hurting -= OnHurting;
            BottomHudManager.Release();
        }

        private static void OnHurting(PlayerHurtingEventArgs ev)
        {
            if (!ev.IsAllowed || ev.Attacker == null || ev.Player == null || ev.Attacker.IsSCP || ev.Player.IsSCP || ev.Attacker == ev.Player || ev.Player.Nickname == null || ev.Attacker.Nickname == null || !ev.Player.IsAlive || !ev.Attacker.IsAlive)
                return;

            Config config = UsefulHints.Instance.Config;
            bool isClassDFriendlyFire = ev.Attacker.Team == Team.ClassD && ev.Player.Team == Team.ClassD;

            if (ev.Attacker.Faction == ev.Player.Faction && (!isClassDFriendlyFire || config.ClassDAreTeammates))
            {
                BottomHudManager.ShowTimedMessage(ev.Attacker, HudCardId.FfAttacker, config.FriendlyFireWarning, 1f);
                BottomHudManager.ShowTimedMessage(ev.Player, HudCardId.FfVictim, string.Format(config.DamageTakenWarning, ev.Attacker.Nickname), 2f);
            }

            if (config.EnableCuffedWarning && ev.Player.IsDisarmed)
            {
                BottomHudManager.ShowTimedMessage(ev.Attacker, HudCardId.CuffedAttacker, config.CuffedAttackerWarning, 2f);
                BottomHudManager.ShowTimedMessage(ev.Player, HudCardId.CuffedVictim, string.Format(config.CuffedPlayerWarning, ev.Attacker.Nickname), 2f);
            }
        }
    }
}
