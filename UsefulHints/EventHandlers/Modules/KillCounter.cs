using System.Collections.Generic;
using LabApi.Events.Arguments.PlayerEvents;
using UsefulHints.UI.Center;
using Player = LabApi.Features.Wrappers.Player;

namespace UsefulHints.EventHandlers.Modules
{
    public static class KillCounter
    {
        private const float KillCountDuration = 4f;

        private static readonly Dictionary<Player, int> playerKills = new Dictionary<Player, int>();

        public static void RegisterEvents()
        {
            CenterTextManager.Acquire();
            LabApi.Events.Handlers.PlayerEvents.Death += OnPlayerDied;
            LabApi.Events.Handlers.PlayerEvents.Left += OnPlayerLeft;
            LabApi.Events.Handlers.ServerEvents.WaitingForPlayers += OnWaitingForPlayers;
        }

        public static void UnregisterEvents()
        {
            LabApi.Events.Handlers.PlayerEvents.Death -= OnPlayerDied;
            LabApi.Events.Handlers.PlayerEvents.Left -= OnPlayerLeft;
            LabApi.Events.Handlers.ServerEvents.WaitingForPlayers -= OnWaitingForPlayers;
            playerKills.Clear();
            CenterTextManager.Release();
        }

        private static void OnWaitingForPlayers()
        {
            playerKills.Clear();
        }

        private static void OnPlayerLeft(PlayerLeftEventArgs ev)
        {
            if (ev.Player != null)
            {
                playerKills.Remove(ev.Player);
            }
        }

        private static void OnPlayerDied(PlayerDeathEventArgs ev)
        {
            if (ev.Attacker == null || ev.Attacker == ev.Player)
                return;

            playerKills.TryGetValue(ev.Attacker, out int kills);
            kills++;
            playerKills[ev.Attacker] = kills;

            if (!ev.Attacker.IsHost)
            {
                CenterTextManager.Show(
                    ev.Attacker,
                    CenterTextSlot.KillCount,
                    string.Format(UsefulHints.Instance.Config.KillCountMessage, kills),
                    KillCountDuration);
            }
        }
    }
}
