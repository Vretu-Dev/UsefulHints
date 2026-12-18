using System;
using CustomPlayerEffects;
using InventorySystem.Items;
using InventorySystem.Items.Jailbird;
using LabApi.Events.Arguments.PlayerEvents;
using UnityEngine;
using UsefulHints.UI.Bottom;
using Player = LabApi.Features.Wrappers.Player;

namespace UsefulHints.EventHandlers.Items
{
    public static class ItemPickups
    {
        private const int MaxScp207Doses = 3;
        private const int MaxAntiScp207Doses = 2;
        private const int MaxJailbirdCharges = 5;

        public static void RegisterEvents()
        {
            BottomHudManager.Acquire();
            LabApi.Events.Handlers.PlayerEvents.PickingUpItem += OnPickingUpItem;
            LabApi.Events.Handlers.PlayerEvents.ChangingItem += OnChangingItem;
        }

        public static void UnregisterEvents()
        {
            LabApi.Events.Handlers.PlayerEvents.PickingUpItem -= OnPickingUpItem;
            LabApi.Events.Handlers.PlayerEvents.ChangingItem -= OnChangingItem;
            BottomHudManager.Release();
        }

        private static void OnPickingUpItem(PlayerPickingUpItemEventArgs ev)
        {
            if (!ev.IsAllowed || ev.Player == null || ev.Pickup == null)
                return;

            TryShowScp207Hint(ev.Player, ev.Pickup.Type);

            if (ev.Pickup.Base is JailbirdPickup jailbirdPickup)
            {
                ShowJailbirdHint(ev.Player, jailbirdPickup.TotalCharges, 4f);
            }
        }

        private static void OnChangingItem(PlayerChangingItemEventArgs ev)
        {
            if (!UsefulHints.Instance.Config.ShowHintOnEquipItem)
                return;

            if (!ev.IsAllowed || ev.Player == null || ev.NewItem == null)
                return;

            TryShowScp207Hint(ev.Player, ev.NewItem.Type);

            if (ev.NewItem.Base is JailbirdItem jailbirdItem)
            {
                ShowJailbirdHint(ev.Player, jailbirdItem.TotalChargesPerformed, 2f);
            }
        }

        private static void TryShowScp207Hint(Player player, ItemType itemType)
        {
            if (itemType == ItemType.SCP207 && player.HasEffect<Scp207>())
            {
                byte doses = player.GetEffect<Scp207>().Intensity;
                BottomHudManager.ShowTimedInfo(
                    player,
                    HudCardId.PickupScp207,
                    BottomHudUI.Scp207Color,
                    string.Format(UsefulHints.Instance.Config.Scp207HintMessage, doses),
                    $"{doses}/{MaxScp207Doses}",
                    doses / (float)MaxScp207Doses,
                    4f);
            }
            else if (itemType == ItemType.AntiSCP207 && player.HasEffect<AntiScp207>())
            {
                byte doses = player.GetEffect<AntiScp207>().Intensity;
                BottomHudManager.ShowTimedInfo(
                    player,
                    HudCardId.PickupAntiScp207,
                    BottomHudUI.AntiScp207Color,
                    string.Format(UsefulHints.Instance.Config.AntiScp207HintMessage, doses),
                    $"{doses}/{MaxAntiScp207Doses}",
                    doses / (float)MaxAntiScp207Doses,
                    4f);
            }
        }

        private static void ShowJailbirdHint(Player player, int totalCharges, float duration)
        {
            int remainingCharges = Math.Max(0, MaxJailbirdCharges - totalCharges);
            Color color = remainingCharges > 1 ? BottomHudUI.JailbirdColor : BottomHudUI.JailbirdLowColor;

            BottomHudManager.ShowTimedInfo(
                player,
                HudCardId.PickupJailbird,
                color,
                string.Format(UsefulHints.Instance.Config.JailbirdUseMessage, remainingCharges),
                $"{remainingCharges}/{MaxJailbirdCharges}",
                remainingCharges / (float)MaxJailbirdCharges,
                duration);
        }
    }
}
