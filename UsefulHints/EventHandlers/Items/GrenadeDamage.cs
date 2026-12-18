using System;
using LabApi.Events.Arguments.PlayerEvents;
using PlayerStatsSystem;
using UsefulHints.UI.Center;

namespace UsefulHints.EventHandlers.Items
{
    public static class GrenadeDamage
    {
        private const float GrenadeDamageDuration = 4f;

        public static void RegisterEvents()
        {
            CenterTextManager.Acquire();
            LabApi.Events.Handlers.PlayerEvents.Hurting += OnGrenadeHurting;
        }

        public static void UnregisterEvents()
        {
            LabApi.Events.Handlers.PlayerEvents.Hurting -= OnGrenadeHurting;
            CenterTextManager.Release();
        }

        private static void OnGrenadeHurting(PlayerHurtingEventArgs ev)
        {
            if (!ev.IsAllowed || ev.Attacker == null || ev.Player == null || ev.Player == ev.Attacker)
                return;

            if (ev.DamageHandler is ExplosionDamageHandler explosionDamageHandler)
            {
                float amount = explosionDamageHandler.Damage;
                float remainingHealth = ev.Player.Health - amount;

                if (remainingHealth > 0)
                {
                    CenterTextManager.Show(
                        ev.Attacker,
                        CenterTextSlot.GrenadeDamage,
                        string.Format(UsefulHints.Instance.Config.GrenadeDamageHint, Math.Round(amount)),
                        GrenadeDamageDuration);
                }
            }
        }
    }
}
