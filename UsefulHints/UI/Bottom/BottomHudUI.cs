using System.Collections.Generic;
using DisplayKit.Elements;
using LabApi.Features.Wrappers;
using UnityEngine;
using UsefulHints.UI.Core;

namespace UsefulHints.UI.Bottom
{
    public enum HudCardId
    {
        TimerScp1576,
        TimerScp268,
        TimerScp2176,
        PickupScp207,
        PickupAntiScp207,
        PickupJailbird,
        WarningScp207,
        WarningAntiScp207,
        WarningScp1853,
        AlertScp096,
        FfAttacker,
        FfVictim,
        CuffedAttacker,
        CuffedVictim,
    }

    public sealed class BottomHudUI : HudCardStack<HudCardId>
    {
        public static readonly Color Scp207Color = new Color(0.651f, 0.047f, 0.055f);         // #A60C0E
        public static readonly Color AntiScp207Color = new Color(0.773f, 0.220f, 0.573f);     // #C53892
        public static readonly Color JailbirdColor = new Color(0.000f, 0.718f, 0.922f);       // #00B7EB
        public static readonly Color JailbirdLowColor = new Color(0.780f, 0.220f, 0.016f);    // #C73804

        private static readonly Color Scp1576Color = new Color(1.000f, 0.647f, 0.000f);       // #FFA500
        private static readonly Color Scp268Color = new Color(0.659f, 0.333f, 0.969f);        // #A855F7
        private static readonly Color Scp2176Color = new Color(0.110f, 0.667f, 0.129f);       // #1CAA21
        private static readonly Color AntiScp207WarnColor = new Color(0.161f, 0.412f, 0.678f); // #2969AD
        private static readonly Color Scp1853Color = new Color(0.110f, 0.667f, 0.129f);       // #1CAA21
        private static readonly Color WarningYellow = new Color(0.980f, 0.800f, 0.082f);      // #FACC15
        private static readonly Color DangerRed = new Color(0.937f, 0.267f, 0.267f);          // #EF4444

        private static readonly Color WarningBorder = new Color(0.980f, 0.800f, 0.082f, 0.30f);
        private static readonly Color DangerBorder = new Color(0.937f, 0.267f, 0.267f, 0.35f);
        private static readonly Color DangerBadge = new Color(1.000f, 0.720f, 0.720f, 0.85f);

        public BottomHudUI(Player player, bool spawnImmediately = true)
            : base(player, sortOrder: 150, canvasHeight: 720f, CreateCards, spawnImmediately: spawnImmediately)
        {
        }

        public void ShowTimer(HudCardId id, string formattedTime)
        {
            if (!TryGetCard(id, out AnimatedHudCard card))
                return;

            card.SetBarRatio(1f);
            card.SetRightText(formattedTime);
            ActivateCard(id, card);
        }

        public void UpdateTimer(HudCardId id, float remainingSeconds, float totalSeconds, string configTemplate)
        {
            if (!TryGetCard(id, out AnimatedHudCard card) || !card.IsVisible || card.IsExiting)
                return;

            float ratio = totalSeconds > 0f ? remainingSeconds / totalSeconds : 0f;
            card.SetBarRatio(ratio);

            int displaySeconds = Mathf.Max(1, Mathf.CeilToInt(remainingSeconds));
            card.SetRightText(string.Format(configTemplate, displaySeconds));
        }

        public void ShowInfo(HudCardId id, Color accentColor, string message, string badgeText, float barRatio)
        {
            if (!TryGetCard(id, out AnimatedHudCard card))
                return;

            card.SetAccentColor(accentColor);
            card.SetRightText(badgeText);
            card.SetMessageText(message);
            card.SetBarRatio(barRatio);
            ActivateCard(id, card);
        }

        public void ShowMessage(HudCardId id, string message)
        {
            if (!TryGetCard(id, out AnimatedHudCard card))
                return;

            card.SetMessageText(message);
            ActivateCard(id, card);
        }

        private static Dictionary<HudCardId, AnimatedHudCard> CreateCards(DisplayCanvas canvas)
        {
            return new Dictionary<HudCardId, AnimatedHudCard>
            {
                [HudCardId.TimerScp1576] = new AnimatedHudCard(canvas, "SCP-1576", Scp1576Color, isInfoCard: false),
                [HudCardId.TimerScp268] = new AnimatedHudCard(canvas, "SCP-268", Scp268Color, isInfoCard: false),
                [HudCardId.TimerScp2176] = new AnimatedHudCard(canvas, "SCP-2176", Scp2176Color, isInfoCard: false),

                [HudCardId.PickupScp207] = new AnimatedHudCard(canvas, "SCP-207", Scp207Color, isInfoCard: true),
                [HudCardId.PickupAntiScp207] = new AnimatedHudCard(canvas, "ANTI SCP-207", AntiScp207Color, isInfoCard: true),
                [HudCardId.PickupJailbird] = new AnimatedHudCard(canvas, "JAILBIRD", JailbirdColor, isInfoCard: true),

                [HudCardId.WarningScp207] = CreateAlertCard(canvas, "WARNING", WarningYellow, "SCP-207", Scp207Color, Scp207Color, WarningBorder, AnimatedHudCard.WarningCardWidth),
                [HudCardId.WarningAntiScp207] = CreateAlertCard(canvas, "WARNING", WarningYellow, "ANTI SCP-207", AntiScp207WarnColor, AntiScp207WarnColor, WarningBorder, AnimatedHudCard.WarningCardWidth),
                [HudCardId.WarningScp1853] = CreateAlertCard(canvas, "WARNING", WarningYellow, "SCP-1853", Scp1853Color, Scp1853Color, WarningBorder, AnimatedHudCard.WarningCardWidth),

                [HudCardId.AlertScp096] = CreateAlertCard(canvas, "SCP-096", DangerRed, "TARGET", DangerBadge, DangerRed, DangerBorder, AnimatedHudCard.DefaultCardWidth),

                [HudCardId.FfAttacker] = CreateAlertCard(canvas, "FRIENDLY FIRE", WarningYellow, "WARNING", WarningYellow, WarningYellow, WarningBorder, AnimatedHudCard.WarningCardWidth),
                [HudCardId.FfVictim] = CreateAlertCard(canvas, "FRIENDLY FIRE", DangerRed, "TEAMMATE", DangerBadge, DangerRed, DangerBorder, AnimatedHudCard.WarningCardWidth),
                [HudCardId.CuffedAttacker] = CreateAlertCard(canvas, "CUFFED PLAYER", WarningYellow, "WARNING", WarningYellow, WarningYellow, WarningBorder, AnimatedHudCard.WarningCardWidth),
                [HudCardId.CuffedVictim] = CreateAlertCard(canvas, "CUFFED", DangerRed, "HIT", DangerBadge, DangerRed, DangerBorder, AnimatedHudCard.WarningCardWidth),
            };
        }

        private static AnimatedHudCard CreateAlertCard(
            DisplayCanvas canvas,
            string title,
            Color titleColor,
            string badgeText,
            Color badgeColor,
            Color accentColor,
            Color borderColor,
            float width)
        {
            AnimatedHudCard card = new AnimatedHudCard(
                canvas,
                title,
                accentColor,
                isInfoCard: true,
                width: width,
                showBar: false,
                borderColor: borderColor);

            card.SetTitleColor(titleColor);
            card.SetRightText(badgeText);
            card.SetRightColor(badgeColor);
            return card;
        }
    }
}
