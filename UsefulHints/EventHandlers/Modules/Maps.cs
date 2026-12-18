using System.Collections.Generic;
using LabApi.Features.Wrappers;
using MEC;

namespace UsefulHints.EventHandlers.Modules
{
    public static class Maps
    {
        private static CoroutineHandle broadcastCoroutine;

        public static void RegisterEvents()
        {
            LabApi.Events.Handlers.ServerEvents.RoundStarted += OnRoundStarted;
            LabApi.Events.Handlers.ServerEvents.WaitingForPlayers += StopCoroutine;
            LabApi.Events.Handlers.ServerEvents.RoundRestarted += StopCoroutine;
        }

        public static void UnregisterEvents()
        {
            LabApi.Events.Handlers.ServerEvents.RoundStarted -= OnRoundStarted;
            LabApi.Events.Handlers.ServerEvents.WaitingForPlayers -= StopCoroutine;
            LabApi.Events.Handlers.ServerEvents.RoundRestarted -= StopCoroutine;
            StopCoroutine();
        }

        private static void OnRoundStarted()
        {
            StopCoroutine();
            broadcastCoroutine = Timing.RunCoroutine(DelayedBroadcastCoroutine());
        }

        private static void StopCoroutine()
        {
            if (broadcastCoroutine.IsRunning)
            {
                Timing.KillCoroutines(broadcastCoroutine);
            }

            broadcastCoroutine = default;
        }

        private static IEnumerator<float> DelayedBroadcastCoroutine()
        {
            yield return Timing.WaitForSeconds(445f);

            if (!Round.IsRoundInProgress)
                yield break;

            string warning = UsefulHints.Instance.Config.BroadcastWarningLcz;
            foreach (Player player in Player.ReadyList)
            {
                if (player.IsPlayer && player.IsAlive)
                {
                    player.SendBroadcast(warning, 7);
                }
            }
        }
    }
}
