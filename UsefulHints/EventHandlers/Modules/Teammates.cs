using System.Collections.Generic;
using System.Text;
using LabApi.Features.Wrappers;
using MEC;
using NorthwoodLib.Pools;
using PlayerRoles;

namespace UsefulHints.EventHandlers.Modules
{
    public static class Teammates
    {
        private static readonly Dictionary<Team, List<Player>> teamBuckets = new Dictionary<Team, List<Player>>();
        private static CoroutineHandle teammatesCoroutine;

        public static void RegisterEvents()
        {
            LabApi.Events.Handlers.ServerEvents.RoundStarted += OnRoundStartedTeammates;
            LabApi.Events.Handlers.ServerEvents.WaitingForPlayers += StopCoroutine;
            LabApi.Events.Handlers.ServerEvents.RoundRestarted += StopCoroutine;
        }

        public static void UnregisterEvents()
        {
            LabApi.Events.Handlers.ServerEvents.RoundStarted -= OnRoundStartedTeammates;
            LabApi.Events.Handlers.ServerEvents.WaitingForPlayers -= StopCoroutine;
            LabApi.Events.Handlers.ServerEvents.RoundRestarted -= StopCoroutine;
            StopCoroutine();
        }

        private static void OnRoundStartedTeammates()
        {
            StopCoroutine();
            teammatesCoroutine = Timing.RunCoroutine(DelayedDisplayTeammates());
        }

        private static void StopCoroutine()
        {
            if (teammatesCoroutine.IsRunning)
            {
                Timing.KillCoroutines(teammatesCoroutine);
            }

            teammatesCoroutine = default;
        }

        private static IEnumerator<float> DelayedDisplayTeammates()
        {
            yield return Timing.WaitForSeconds(UsefulHints.Instance.Config.TeammateHintDelay);

            if (!Round.IsRoundInProgress)
                yield break;

            DisplayTeammates();
        }

        private static void DisplayTeammates()
        {
            Config config = UsefulHints.Instance.Config;

            try
            {
                foreach (Player player in Player.ReadyList)
                {
                    if (!player.IsAlive)
                        continue;

                    if (!teamBuckets.TryGetValue(player.Team, out List<Player> bucket))
                    {
                        bucket = ListPool<Player>.Shared.Rent();
                        teamBuckets[player.Team] = bucket;
                    }

                    bucket.Add(player);
                }

                StringBuilder sb = StringBuilderPool.Shared.Rent();
                try
                {
                    foreach (List<Player> bucket in teamBuckets.Values)
                    {
                        if (bucket.Count == 1)
                        {
                            Player solo = bucket[0];
                            if (solo.IsPlayer)
                            {
                                solo.SendHint(config.AloneHintMessage, config.AloneMessageDuration);
                            }

                            continue;
                        }

                        for (int i = 0; i < bucket.Count; i++)
                        {
                            Player recipient = bucket[i];
                            if (!recipient.IsPlayer)
                                continue;

                            sb.Clear();
                            for (int j = 0; j < bucket.Count; j++)
                            {
                                if (i == j)
                                    continue;

                                if (sb.Length > 0)
                                    sb.Append('\n');

                                sb.Append(bucket[j].Nickname);
                            }

                            recipient.SendHint(
                                string.Format(config.TeammateHintMessage, sb.ToString()),
                                config.TeammateMessageDuration);
                        }
                    }
                }
                finally
                {
                    StringBuilderPool.Shared.Return(sb);
                }
            }
            finally
            {
                foreach (List<Player> bucket in teamBuckets.Values)
                {
                    ListPool<Player>.Shared.Return(bucket);
                }

                teamBuckets.Clear();
            }
        }
    }
}
