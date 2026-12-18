using System;
using System.Collections.Generic;
using DisplayKit.Elements;
using DisplayKit.Enums;
using LabApi.Features.Extensions.DisplayKit;
using LabApi.Features.Wrappers;
using MEC;
using Mirror;
using UnityEngine;
using UnityEngine.UIElements;

namespace UsefulHints.UI.Center
{
    public enum CenterTextSlot
    {
        KillCount = 0,
        GrenadeDamage = 1,
    }

    public sealed class CenterTextUI : IDisposable
    {
        private const float FadeOutDuration = 0.25f;

        private sealed class TextSlotEntry
        {
            public DisplayText Text { get; }
            public bool IsVisible { get; set; }
            public bool IsFading { get; set; }
            public float FadeProgress { get; set; }
            public string LastContent { get; set; } = string.Empty;

            public TextSlotEntry(DisplayElement parent)
            {
                Text = parent.AddCenteredText(string.Empty, Color.white, 22, FontType.RobotoBold)
                    .ExcludeFromLayout()
                    .WithMarginTop(4)
                    .WithOpacity(0f)
                    .WithTextShadow(Color.black, new Vector2(2, 2), 4);
            }

            public void HideImmediate()
            {
                Text.WithOpacity(0f);
                Text.ExcludeFromLayout();
                IsVisible = false;
                IsFading = false;
                FadeProgress = 0f;
            }
        }

        private readonly Player _player;
        private readonly DisplayCanvas _canvas;
        private readonly TextSlotEntry[] _slots;

        private CoroutineHandle _fadeCoroutine;
        private bool _isSpawned;
        private bool _isConstructed;

        public CenterTextUI(Player player, bool spawnImmediately = true)
        {
            _player = player;

            _canvas = DisplayCanvas.Create()
                .WithSortOrder(190)
                .PositionAbsolute()
                .WithTop(Length.Percent(54))
                .WithWidth(Length.Percent(100))
                .FlexColumn()
                .AlignItemsCenter();

            _canvas.OnPlayerCanvasConstructed += OnCanvasConstructed;

            _slots = new[]
            {
                new TextSlotEntry(_canvas),
                new TextSlotEntry(_canvas),
            };

            if (spawnImmediately)
            {
                _canvas.Spawn(_player);
                _isSpawned = true;
            }
        }

        public void Show(CenterTextSlot slot, string text)
        {
            if (_player == null || _player.IsDestroyed)
                return;

            TextSlotEntry entry = _slots[(int)slot];
            bool needsFullOpacity = !entry.IsVisible || entry.IsFading;
            entry.IsFading = false;
            entry.FadeProgress = 0f;

            if (entry.LastContent != text)
            {
                entry.LastContent = text;
                entry.Text.Content = text;
            }

            if (needsFullOpacity)
            {
                entry.Text.WithOpacity(1f);
            }

            if (!entry.IsVisible)
            {
                entry.Text.IncludeInLayout();
                entry.IsVisible = true;
            }

            if (!_isSpawned)
            {
                _canvas.Spawn(_player);
                _isSpawned = true;
            }
        }

        public void Hide(CenterTextSlot slot, bool animated = true)
        {
            TextSlotEntry entry = _slots[(int)slot];
            if (!entry.IsVisible)
                return;

            if (!animated || !_isConstructed || _player == null || _player.IsDestroyed)
            {
                entry.HideImmediate();
                return;
            }

            entry.IsFading = true;
            entry.FadeProgress = 0f;

            if (!_fadeCoroutine.IsRunning)
            {
                _fadeCoroutine = Timing.RunCoroutine(FadeLoop());
            }
        }

        public void HideAllImmediate()
        {
            StopFade();

            for (int i = 0; i < _slots.Length; i++)
            {
                if (_slots[i].IsVisible)
                    _slots[i].HideImmediate();
            }
        }

        public void Dispose()
        {
            _canvas.OnPlayerCanvasConstructed -= OnCanvasConstructed;
            StopFade();
            _canvas.Destroy();
        }

        private void StopFade()
        {
            if (_fadeCoroutine.IsRunning)
            {
                Timing.KillCoroutines(_fadeCoroutine);
            }

            _fadeCoroutine = default;
        }

        private void OnCanvasConstructed(NetworkConnectionToClient connection)
        {
            if (_player == null || _player.IsDestroyed || connection == null)
                return;

            if (_player.Connection != null && connection.connectionId == _player.Connection.connectionId)
            {
                _isConstructed = true;
            }
        }

        private IEnumerator<float> FadeLoop()
        {
            while (true)
            {
                yield return Timing.WaitForOneFrame;

                if (_player == null || _player.IsDestroyed)
                    yield break;

                float dt = Mathf.Clamp(Time.deltaTime, 0.001f, 0.05f);
                bool anyFading = false;

                for (int i = 0; i < _slots.Length; i++)
                {
                    TextSlotEntry entry = _slots[i];
                    if (!entry.IsVisible || !entry.IsFading)
                        continue;

                    entry.FadeProgress = Mathf.Min(1f, entry.FadeProgress + (dt / FadeOutDuration));
                    entry.Text.WithOpacity(1f - entry.FadeProgress);

                    if (entry.FadeProgress < 1f)
                    {
                        anyFading = true;
                    }
                    else
                    {
                        entry.HideImmediate();
                    }
                }

                if (!anyFading)
                    yield break;
            }
        }
    }
}
