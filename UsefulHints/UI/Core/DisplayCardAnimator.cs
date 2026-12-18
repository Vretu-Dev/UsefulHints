using System;
using System.Collections.Generic;
using LabApi.Features.Wrappers;
using MEC;
using UnityEngine;

namespace UsefulHints.UI.Core
{
    public sealed class DisplayCardAnimator : IDisposable
    {
        public const float DefaultDuration = 0.26f;

        private readonly Player _player;
        private readonly AnimatedHudCard[] _cards;
        private readonly float _duration;
        private CoroutineHandle _animCoroutine;

        public DisplayCardAnimator(Player player, AnimatedHudCard[] cards, float duration = DefaultDuration)
        {
            _player = player;
            _cards = cards;
            _duration = duration > 0f ? duration : DefaultDuration;
        }

        public void AnimateTo(AnimatedHudCard card, float targetBottom, float targetOpacity)
        {
            card.StartBottom = card.CurrentBottom;
            card.TargetBottom = targetBottom;
            card.StartOpacity = card.CurrentOpacity;
            card.TargetOpacity = targetOpacity;
            card.AnimProgress = 0f;
            EnsureRunning();
        }

        private void EnsureRunning()
        {
            if (!_animCoroutine.IsRunning)
            {
                _animCoroutine = Timing.RunCoroutine(AnimateLoop());
            }
        }

        public void Stop()
        {
            if (_animCoroutine.IsRunning)
            {
                Timing.KillCoroutines(_animCoroutine);
            }

            _animCoroutine = default;
        }

        public void Dispose() => Stop();

        private IEnumerator<float> AnimateLoop()
        {
            while (true)
            {
                yield return Timing.WaitForOneFrame;

                if (_player == null || _player.IsDestroyed)
                    yield break;

                float dt = Mathf.Clamp(Time.deltaTime, 0.001f, 0.05f);
                bool anyAnimating = false;

                for (int i = 0; i < _cards.Length; i++)
                {
                    AnimatedHudCard card = _cards[i];
                    if (!card.IsVisible || card.AnimProgress >= 1f)
                        continue;

                    card.AnimProgress = Mathf.Min(1f, card.AnimProgress + (dt / _duration));
                    float inv = 1f - card.AnimProgress;
                    float eased = 1f - (inv * inv * inv); // EaseOutCubic

                    card.CurrentBottom = Mathf.Lerp(card.StartBottom, card.TargetBottom, eased);
                    card.CurrentOpacity = Mathf.Lerp(card.StartOpacity, card.TargetOpacity, eased);
                    card.ApplyTransform();

                    if (card.AnimProgress < 1f)
                    {
                        anyAnimating = true;
                    }
                    else if (card.IsExiting)
                    {
                        card.HideImmediate();
                    }
                }

                if (!anyAnimating)
                    yield break;
            }
        }
    }
}
