using DisplayKit.Elements;
using DisplayKit.Enums;
using LabApi.Features.Extensions.DisplayKit;
using UnityEngine;
using UnityEngine.UIElements;

namespace UsefulHints.UI.Core
{
    public sealed class AnimatedHudCard
    {
        public const float DefaultCardWidth = 340f;
        public const float WarningCardWidth = 390f;
        public const float EntryBottom = -84f;

        private const float TimerCardHeight = 58f;
        private const float WarningCardHeight = 64f;
        private const float InfoCardHeight = 72f;

        private static readonly Color CardBackground = new Color(0.07f, 0.07f, 0.09f, 0.82f);
        private static readonly Color SubtleBorder = new Color(1f, 1f, 1f, 0.10f);
        private static readonly Color InfoBadgeColor = new Color(1f, 1f, 1f, 0.72f);

        private readonly DisplayElement _card;
        private readonly DisplayText _titleText;
        private readonly DisplayText _rightText;
        private readonly DisplayText _messageText;
        private readonly DisplayElement _barTrack;
        private readonly DisplayElement _barFill;
        private readonly float _centerOffsetX;

        private Color _currentAccentColor;
        private string _lastRightContent = string.Empty;
        private string _lastMessageContent = string.Empty;
        private float _lastBarRatio = -1f;

        public float Height { get; }
        public bool IsVisible { get; private set; }
        public bool IsExiting { get; set; }

        public float CurrentBottom { get; set; } = EntryBottom;
        public float StartBottom { get; set; } = EntryBottom;
        public float TargetBottom { get; set; } = EntryBottom;

        public float CurrentOpacity { get; set; }
        public float StartOpacity { get; set; }
        public float TargetOpacity { get; set; }

        public float AnimProgress { get; set; } = 1f;

        public AnimatedHudCard(
            DisplayElement parent,
            string title,
            Color accentColor,
            bool isInfoCard,
            float width = DefaultCardWidth,
            bool showBar = true,
            Color? borderColor = null)
        {
            Height = isInfoCard
                ? (showBar ? InfoCardHeight : WarningCardHeight)
                : TimerCardHeight;
            _centerOffsetX = -(width / 2f);
            _currentAccentColor = accentColor;
            Color trackColor = new Color(accentColor.r, accentColor.g, accentColor.b, 0.20f);

            _card = parent.AddElement()
                .ExcludeFromLayout()
                .PositionAbsolute()
                .PlaceBottomLeft(0, Length.Percent(50))
                .Translate(_centerOffsetX, -EntryBottom)
                .WithSize(width, Height)
                .WithOpacity(0f)
                .WithBackground(CardBackground)
                .WithBorder(1, borderColor ?? SubtleBorder)
                .WithBorderLeft(4, accentColor)
                .WithBorderRadius(8)
                .WithPadding(8, 14)
                .FlexColumn()
                .JustifyContent(Justify.SpaceBetween);

            DisplayElement headerRow = _card.AddElement()
                .WithWidth(Length.Percent(100))
                .FlexRow()
                .JustifyContent(Justify.SpaceBetween)
                .AlignItemsCenter();

            _titleText = headerRow.AddText(title, accentColor, isInfoCard ? 13 : 15, FontType.RobotoBold)
                .WithTextShadow(Color.black, new Vector2(1, 1), 2);

            _rightText = headerRow.AddText(string.Empty, isInfoCard ? InfoBadgeColor : Color.white, isInfoCard ? 13 : 16, FontType.RobotoBold)
                .WithTextShadow(Color.black, new Vector2(1, 1), 2);

            if (isInfoCard)
            {
                _messageText = _card.AddText(string.Empty, Color.white, 14, FontType.RobotoBold)
                    .WithTextShadow(Color.black, new Vector2(1, 1), 2);
            }

            if (showBar)
            {
                _barTrack = _card.AddElement()
                    .WithSize(Length.Percent(100), 6)
                    .WithBackground(trackColor)
                    .WithBorderRadius(3);

                _barFill = _barTrack.AddFullSizeElement()
                    .WithBackground(accentColor)
                    .WithBorderRadius(3)
                    .WithWidthRatio(1f);

                _lastBarRatio = 1f;
            }
        }

        public void SetAccentColor(Color accentColor)
        {
            if (_currentAccentColor == accentColor)
                return;

            _currentAccentColor = accentColor;
            Color trackColor = new Color(accentColor.r, accentColor.g, accentColor.b, 0.20f);

            _card.WithBorderLeft(4, accentColor);
            _titleText.WithTextColor(accentColor);

            if (_barTrack != null)
                _barTrack.WithBackground(trackColor);

            if (_barFill != null)
                _barFill.WithBackground(accentColor);
        }

        public void SetTitleColor(Color color) => _titleText.WithTextColor(color);

        public void SetRightColor(Color color) => _rightText.WithTextColor(color);

        public void SetRightText(string text)
        {
            if (_lastRightContent != text)
            {
                _lastRightContent = text;
                _rightText.Content = text;
            }
        }

        public void SetMessageText(string text)
        {
            if (_messageText != null && _lastMessageContent != text)
            {
                _lastMessageContent = text;
                _messageText.Content = text;
            }
        }

        public void SetBarRatio(float ratio)
        {
            if (_barFill == null)
                return;

            float clamped = Mathf.Clamp01(ratio);
            if (Mathf.Abs(_lastBarRatio - clamped) <= 0.0005f)
                return;

            _lastBarRatio = clamped;
            _barFill.WithWidthRatio(clamped);
        }

        public void PrepareEntry()
        {
            CurrentBottom = EntryBottom;
            CurrentOpacity = 0f;
            ApplyTransform();
            _card.IncludeInLayout();
            IsVisible = true;
        }

        public void SnapTo(float bottom, float opacity)
        {
            CurrentBottom = bottom;
            StartBottom = bottom;
            TargetBottom = bottom;
            CurrentOpacity = opacity;
            StartOpacity = opacity;
            TargetOpacity = opacity;
            AnimProgress = 1f;
            ApplyTransform();

            if (!IsVisible)
            {
                _card.IncludeInLayout();
                IsVisible = true;
            }
        }

        public void ApplyTransform()
        {
            _card.Translate(_centerOffsetX, -CurrentBottom);
            _card.WithOpacity(CurrentOpacity);
        }

        public void HideImmediate()
        {
            _card.ExcludeFromLayout();
            IsVisible = false;
            IsExiting = false;
            CurrentBottom = EntryBottom;
            StartBottom = EntryBottom;
            TargetBottom = EntryBottom;
            CurrentOpacity = 0f;
            StartOpacity = 0f;
            TargetOpacity = 0f;
            AnimProgress = 1f;
            _lastRightContent = string.Empty;
            _lastMessageContent = string.Empty;
        }
    }
}
