using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.Arguments.ServerEvents;
using LabApi.Features.Wrappers;
using MapGeneration;
using PlayerRoles;

namespace UsefulHints.EventHandlers.Modules
{
    public static class LastHumanBroadcast
    {
        private static bool hasBroadcastBeenSent;

        public static void RegisterEvents()
        {
            LabApi.Events.Handlers.PlayerEvents.Death += OnPlayerDied;
            LabApi.Events.Handlers.ServerEvents.WaitingForPlayers += OnWaitingForPlayers;
            LabApi.Events.Handlers.ServerEvents.WaveRespawned += OnRespawnedTeam;
        }

        public static void UnregisterEvents()
        {
            LabApi.Events.Handlers.PlayerEvents.Death -= OnPlayerDied;
            LabApi.Events.Handlers.ServerEvents.WaitingForPlayers -= OnWaitingForPlayers;
            LabApi.Events.Handlers.ServerEvents.WaveRespawned -= OnRespawnedTeam;
            hasBroadcastBeenSent = false;
        }

        private static void OnWaitingForPlayers() => hasBroadcastBeenSent = false;

        private static void OnRespawnedTeam(WaveRespawnedEventArgs ev) => hasBroadcastBeenSent = false;

        private static void OnPlayerDied(PlayerDeathEventArgs ev)
        {
            if (ev.Player == null)
                return;

            Config config = UsefulHints.Instance.Config;
            bool ignoreTutorial = config.IgnoreTutorialRole;
            Player lastAlive = null;

            foreach (Player player in Player.ReadyList)
            {
                if (!player.IsHuman || (ignoreTutorial && player.IsTutorial))
                    continue;

                if (lastAlive != null)
                {
                    hasBroadcastBeenSent = false;
                    return;
                }

                lastAlive = player;
            }

            if (lastAlive != null && !hasBroadcastBeenSent)
            {
                if (lastAlive.IsPlayer)
                {
                    lastAlive.SendBroadcast(config.BroadcastForHuman, 10);
                }

                string zone = GetZoneName(lastAlive);
                string teamName = GetRoleTeamName(lastAlive);
                string message = string.Format(config.BroadcastForScp, lastAlive.Nickname, teamName, zone);

                foreach (Player player in Player.ReadyList)
                {
                    if (player.IsPlayer && player.IsSCP)
                    {
                        player.SendBroadcast(message, 10);
                    }
                }

                hasBroadcastBeenSent = true;
            }
        }

        private static string GetZoneName(Player player)
        {
            switch (player.Zone)
            {
                case FacilityZone.LightContainment:
                    return "Light Containment";
                case FacilityZone.HeavyContainment:
                    return "Heavy Containment";
                case FacilityZone.Entrance:
                    return "Entrance Zone";
                case FacilityZone.Surface:
                    return "Surface";
                default:
                    return "Unknown Zone";
            }
        }

        private static string GetRoleTeamName(Player player)
        {
            switch (player.Team)
            {
                case Team.FoundationForces:
                    return "<color=#0096FF>Mobile Task Force</color>";
                case Team.ClassD:
                    return "<color=#FF8E00>Class D</color>";
                case Team.Scientists:
                    return "<color=#FFFF7C>Scientist</color>";
                case Team.ChaosInsurgency:
                    return "<color=#15853D>Chaos Insurgency</color>";
                default:
                    return "Unknown Team";
            }
        }
    }
}
