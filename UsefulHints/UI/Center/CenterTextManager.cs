using System.Collections.Generic;
using MEC;
using UsefulHints.UI.Core;
using Player = LabApi.Features.Wrappers.Player;

namespace UsefulHints.UI.Center
{
    public static class CenterTextManager
    {
        private static readonly PlayerCoroutineTracker<CenterTextSlot> coroutines = new PlayerCoroutineTracker<CenterTextSlot>();

        private static readonly PlayerUiRegistry<CenterTextUI> registry = new PlayerUiRegistry<CenterTextUI>(
            factory: static (player, spawn) => new CenterTextUI(player, spawn),
            onPlayerLeft: coroutines.CancelForPlayer,
            onWaitingForPlayers: ClearDisplays,
            onCleanupAll: coroutines.KillAll);

        public static void Acquire() => registry.Acquire();

        public static void Release() => registry.Release();

        public static void Show(Player player, CenterTextSlot slot, string text, float duration)
        {
            if (player == null || player.IsDestroyed || !player.IsPlayer || !player.IsReady)
                return;

            coroutines.Cancel(player, slot);

            CenterTextUI ui = registry.GetOrCreate(player);
            ui.Show(slot, text);

            CoroutineHandle handle = Timing.RunCoroutine(HideAfterDelay(player, ui, slot, duration));
            coroutines.Track(player, slot, handle);
        }

        private static IEnumerator<float> HideAfterDelay(Player player, CenterTextUI ui, CenterTextSlot slot, float duration)
        {
            yield return Timing.WaitForSeconds(duration);

            if (player != null && !player.IsDestroyed)
            {
                ui.Hide(slot, animated: true);
            }

            coroutines.Untrack(player, slot);
        }

        private static void ClearDisplays()
        {
            coroutines.KillAll();

            foreach (CenterTextUI ui in registry.Values)
            {
                ui.HideAllImmediate();
            }
        }
    }
}
