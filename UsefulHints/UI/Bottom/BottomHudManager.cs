using System;
using System.Collections.Generic;
using LabApi.Events.Arguments.PlayerEvents;
using MEC;
using UnityEngine;
using UsefulHints.UI.Core;
using Player = LabApi.Features.Wrappers.Player;

namespace UsefulHints.UI.Bottom
{
    public static class BottomHudManager
    {
        private const float TimerUpdateInterval = 0.2f;
        private const float EffectCheckGracePeriod = 0.4f;

        private static readonly PlayerCoroutineTracker<HudCardId> coroutines = new PlayerCoroutineTracker<HudCardId>();

        private static readonly PlayerUiRegistry<BottomHudUI> registry = new PlayerUiRegistry<BottomHudUI>(
            factory: static (player, spawn) => new BottomHudUI(player, spawn),
            onPlayerLeft: coroutines.CancelForPlayer,
            onWaitingForPlayers: ClearActiveCards,
            onCleanupAll: coroutines.KillAll);

        private static int _refCount;

        public static void Acquire()
        {
            _refCount++;
            if (_refCount == 1)
            {
                LabApi.Events.Handlers.PlayerEvents.Death += OnPlayerDied;
            }

            registry.Acquire();
        }

        public static void Release()
        {
            if (_refCount == 0)
                return;

            _refCount--;
            if (_refCount == 0)
            {
                LabApi.Events.Handlers.PlayerEvents.Death -= OnPlayerDied;
            }

            registry.Release();
        }

        public static void StartTimer(
            Player player,
            HudCardId cardId,
            float totalDuration,
            string configTemplate,
            bool requireAlive,
            Func<Player, bool> isEffectActive = null)
        {
            if (player == null || player.IsDestroyed || !player.IsPlayer || (requireAlive ? !player.IsAlive : !player.IsReady))
                return;

            StopCard(player, cardId);

            BottomHudUI ui = registry.GetOrCreate(player);
            CoroutineHandle handle = Timing.RunCoroutine(
                RunTimer(player, ui, cardId, totalDuration, configTemplate, requireAlive, isEffectActive));

            coroutines.Track(player, cardId, handle);
        }

        public static void ShowTimedInfo(
            Player player,
            HudCardId cardId,
            Color accentColor,
            string message,
            string badgeText,
            float barRatio,
            float duration)
        {
            if (player == null || player.IsDestroyed || !player.IsPlayer || !player.IsAlive)
                return;

            coroutines.Cancel(player, cardId);

            BottomHudUI ui = registry.GetOrCreate(player);
            ui.ShowInfo(cardId, accentColor, message, badgeText, barRatio);
            ScheduleHide(player, ui, cardId, duration);
        }

        public static void ShowTimedMessage(Player player, HudCardId cardId, string message, float duration)
        {
            if (player == null || player.IsDestroyed || !player.IsPlayer || !player.IsAlive)
                return;

            coroutines.Cancel(player, cardId);

            BottomHudUI ui = registry.GetOrCreate(player);
            ui.ShowMessage(cardId, message);
            ScheduleHide(player, ui, cardId, duration);
        }

        public static void StopCard(Player player, HudCardId cardId)
        {
            if (player == null)
                return;

            coroutines.Cancel(player, cardId);

            if (registry.TryGet(player, out BottomHudUI ui))
            {
                ui.RemoveCard(cardId);
            }
        }

        private static void ScheduleHide(Player player, BottomHudUI ui, HudCardId cardId, float duration)
        {
            CoroutineHandle handle = Timing.RunCoroutine(HideAfterDelay(player, ui, cardId, duration));
            coroutines.Track(player, cardId, handle);
        }

        private static IEnumerator<float> RunTimer(
            Player player,
            BottomHudUI ui,
            HudCardId cardId,
            float totalDuration,
            string configTemplate,
            bool requireAlive,
            Func<Player, bool> isEffectActive)
        {
            float remaining = totalDuration;
            float elapsed = 0f;

            ui.ShowTimer(cardId, string.Format(configTemplate, Mathf.CeilToInt(remaining)));

            while (remaining > 0f)
            {
                yield return Timing.WaitForSeconds(TimerUpdateInterval);
                remaining -= TimerUpdateInterval;
                elapsed += TimerUpdateInterval;

                if (player == null || player.IsDestroyed || (requireAlive ? !player.IsAlive : !player.IsReady))
                    break;

                if (isEffectActive != null && elapsed >= EffectCheckGracePeriod && !isEffectActive(player))
                    break;

                if (remaining > 0f)
                    ui.UpdateTimer(cardId, remaining, totalDuration, configTemplate);
            }

            if (player != null && !player.IsDestroyed)
            {
                ui.RemoveCard(cardId);
            }

            coroutines.Untrack(player, cardId);
        }

        private static IEnumerator<float> HideAfterDelay(Player player, BottomHudUI ui, HudCardId cardId, float duration)
        {
            yield return Timing.WaitForSeconds(duration);

            if (player != null && !player.IsDestroyed)
            {
                ui.RemoveCard(cardId);
            }

            coroutines.Untrack(player, cardId);
        }

        private static void OnPlayerDied(PlayerDeathEventArgs ev)
        {
            if (ev.Player == null)
                return;

            registry.TryGet(ev.Player, out BottomHudUI ui);
            coroutines.CancelForPlayer(
                ev.Player,
                ui,
                static cardId => cardId != HudCardId.TimerScp2176,
                static (hud, cardId) => hud?.RemoveCard(cardId));
        }

        private static void ClearActiveCards()
        {
            coroutines.KillAll();

            foreach (BottomHudUI ui in registry.Values)
            {
                ui.ClearAll();
            }
        }
    }
}
