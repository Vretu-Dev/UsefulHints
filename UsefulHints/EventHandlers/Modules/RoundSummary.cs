using System;
using System.Collections.Generic;
using System.Text;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.Arguments.ServerEvents;
using LabApi.Features.Wrappers;
using NorthwoodLib.Pools;
using PlayerRoles;
using PlayerStatsSystem;
using static Broadcast;

namespace UsefulHints.EventHandlers.Modules
{
    public static class RoundSummary
    {
        private static readonly Dictionary<Player, int> scpKills = new Dictionary<Player, int>();
        private static readonly Dictionary<Player, int> humanKills = new Dictionary<Player, int>();
        private static readonly Dictionary<Player, float> humanDamage = new Dictionary<Player, float>();
        private static readonly Dictionary<Player, string> playerNicknames = new Dictionary<Player, string>();

        private static string firstEscaperName;
        private static string firstScpKillerName;
        private static TimeSpan escapeTime;

        public static void RegisterEvents()
        {
            LabApi.Events.Handlers.PlayerEvents.Death += OnPlayerDied;
            LabApi.Events.Handlers.PlayerEvents.Dying += OnPlayerDying;
            LabApi.Events.Handlers.PlayerEvents.Escaping += OnPlayerEscaping;
            LabApi.Events.Handlers.PlayerEvents.Hurting += OnPlayerHurting;
            LabApi.Events.Handlers.ServerEvents.RoundEnded += OnRoundEnded;
            LabApi.Events.Handlers.ServerEvents.WaitingForPlayers += ResetState;
        }

        public static void UnregisterEvents()
        {
            LabApi.Events.Handlers.PlayerEvents.Death -= OnPlayerDied;
            LabApi.Events.Handlers.PlayerEvents.Dying -= OnPlayerDying;
            LabApi.Events.Handlers.PlayerEvents.Escaping -= OnPlayerEscaping;
            LabApi.Events.Handlers.PlayerEvents.Hurting -= OnPlayerHurting;
            LabApi.Events.Handlers.ServerEvents.RoundEnded -= OnRoundEnded;
            LabApi.Events.Handlers.ServerEvents.WaitingForPlayers -= ResetState;
            ResetState();
        }

        private static void OnPlayerHurting(PlayerHurtingEventArgs ev)
        {
            if (!ev.IsAllowed || ev.Attacker == null || ev.Player == null || ev.Attacker == ev.Player)
                return;

            if (!ev.Attacker.IsSCP && ev.Player.IsSCP && ev.DamageHandler is StandardDamageHandler standardDamageHandler)
            {
                playerNicknames[ev.Attacker] = ev.Attacker.Nickname;
                humanDamage.TryGetValue(ev.Attacker, out float currentDamage);
                humanDamage[ev.Attacker] = currentDamage + standardDamageHandler.Damage;
            }
        }

        private static void OnPlayerDying(PlayerDyingEventArgs ev)
        {
            if (!ev.IsAllowed || ev.Player == null || ev.Attacker == null || ev.Attacker == ev.Player)
                return;

            if (firstScpKillerName == null && ev.Player.IsSCP && ev.Player.Role != RoleTypeId.Scp0492)
            {
                firstScpKillerName = ev.Attacker.Nickname;
            }
        }

        private static void OnPlayerDied(PlayerDeathEventArgs ev)
        {
            if (ev.Attacker == null || ev.Player == null || ev.Attacker == ev.Player)
                return;

            playerNicknames[ev.Attacker] = ev.Attacker.Nickname;

            Dictionary<Player, int> targetKills = ev.Attacker.IsSCP ? scpKills : humanKills;
            targetKills.TryGetValue(ev.Attacker, out int kills);
            targetKills[ev.Attacker] = kills + 1;
        }

        private static void OnPlayerEscaping(PlayerEscapingEventArgs ev)
        {
            if (firstEscaperName == null && ev.IsAllowed && ev.Player != null)
            {
                firstEscaperName = ev.Player.Nickname;
                escapeTime = Round.Duration;
            }
        }

        private static void OnRoundEnded(RoundEndedEventArgs ev)
        {
            Config config = UsefulHints.Instance.Config;

            Player humanKiller = GetTopPlayer(humanKills);
            Player scpKiller = GetTopPlayer(scpKills);
            Player topDamageDealer = GetTopPlayer(humanDamage);

            StringBuilder sb = StringBuilderPool.Shared.Rent();

            if (humanKiller != null)
                AppendLine(sb, string.Format(config.HumanKillMessage, GetNickname(humanKiller), humanKills[humanKiller]));
            if (scpKiller != null)
                AppendLine(sb, string.Format(config.ScpKillMessage, GetNickname(scpKiller), scpKills[scpKiller]));
            if (topDamageDealer != null)
                AppendLine(sb, string.Format(config.TopDamageMessage, GetNickname(topDamageDealer), (int)Math.Round(humanDamage[topDamageDealer])));
            if (firstEscaperName != null)
                AppendLine(sb, string.Format(config.EscaperMessage, firstEscaperName, escapeTime.Minutes.ToString("D2"), escapeTime.Seconds.ToString("D2")));
            if (firstScpKillerName != null)
                AppendLine(sb, string.Format(config.FirstScpKillerMessage, firstScpKillerName));

            string text = StringBuilderPool.Shared.ToStringReturn(sb);
            if (!string.IsNullOrEmpty(text))
            {
                Server.SendBroadcast(text, config.RoundSummaryMessageDuration, BroadcastFlags.Normal, true);
            }
        }

        private static void AppendLine(StringBuilder sb, string line)
        {
            if (sb.Length > 0)
                sb.Append('\n');

            sb.Append(line);
        }

        private static void ResetState()
        {
            scpKills.Clear();
            humanKills.Clear();
            humanDamage.Clear();
            playerNicknames.Clear();
            firstEscaperName = null;
            firstScpKillerName = null;
            escapeTime = TimeSpan.Zero;
        }

        private static string GetNickname(Player player)
        {
            if (player != null && !player.IsDestroyed && !string.IsNullOrEmpty(player.Nickname))
                return player.Nickname;

            return player != null && playerNicknames.TryGetValue(player, out string cachedName) ? cachedName : "Unknown";
        }

        private static Player GetTopPlayer<T>(Dictionary<Player, T> stats) where T : struct, IComparable<T>
        {
            Player topPlayer = null;
            T maxValue = default;

            foreach (KeyValuePair<Player, T> entry in stats)
            {
                if (entry.Key == null)
                    continue;

                if (entry.Value.CompareTo(maxValue) > 0)
                {
                    topPlayer = entry.Key;
                    maxValue = entry.Value;
                }
            }

            return topPlayer;
        }
    }
}
