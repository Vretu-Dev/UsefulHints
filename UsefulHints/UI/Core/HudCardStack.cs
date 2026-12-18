using System;
using System.Collections.Generic;
using DisplayKit.Elements;
using LabApi.Features.Extensions.DisplayKit;
using LabApi.Features.Wrappers;
using Mirror;
using UnityEngine;

namespace UsefulHints.UI.Core
{
    public abstract class HudCardStack<TKey> : IDisposable
    {
        private const float BaseBottom = 24f;
        private const float CardGap = 8f;

        private readonly Player _player;
        private readonly DisplayCanvas _canvas;
        private readonly Dictionary<TKey, AnimatedHudCard> _cards;
        private readonly List<TKey> _activeOrder;
        private readonly DisplayCardAnimator _animator;
        private readonly EqualityComparer<TKey> _comparer = EqualityComparer<TKey>.Default;

        private bool _isSpawned;
        private bool _isConstructed;

        protected HudCardStack(
            Player player,
            int sortOrder,
            float canvasHeight,
            Func<DisplayCanvas, Dictionary<TKey, AnimatedHudCard>> cardFactory,
            bool spawnImmediately = true)
        {
            _player = player;

            _canvas = DisplayCanvas.Create()
                .WithSortOrder(sortOrder)
                .PositionAbsolute()
                .WithBottom(0)
                .WithLeft(0)
                .WithRight(0)
                .WithHeight(canvasHeight);

            _canvas.OnPlayerCanvasConstructed += OnCanvasConstructed;

            _cards = cardFactory(_canvas);
            _activeOrder = new List<TKey>(_cards.Count);

            AnimatedHudCard[] cardArray = new AnimatedHudCard[_cards.Count];
            _cards.Values.CopyTo(cardArray, 0);
            _animator = new DisplayCardAnimator(_player, cardArray);

            if (spawnImmediately)
            {
                _canvas.Spawn(_player);
                _isSpawned = true;
            }
        }

        protected bool TryGetCard(TKey key, out AnimatedHudCard card)
        {
            if (_player == null || _player.IsDestroyed)
            {
                card = null;
                return false;
            }

            return _cards.TryGetValue(key, out card);
        }

        protected void ActivateCard(TKey key, AnimatedHudCard card)
        {
            _activeOrder.Remove(key);
            _activeOrder.Insert(0, key);

            bool wasVisible = card.IsVisible && !card.IsExiting;
            card.IsExiting = false;

            if (_isConstructed)
            {
                if (!card.IsVisible)
                    card.PrepareEntry();

                UpdateStackTargets(hasNewKey: !wasVisible, newlyActivatedKey: key);
            }
            else
            {
                SnapStackLayout();
            }

            if (!_isSpawned)
            {
                _canvas.Spawn(_player);
                _isSpawned = true;
            }
        }

        public void RemoveCard(TKey key)
        {
            int removedIndex = _activeOrder.IndexOf(key);
            if (removedIndex < 0 || !_cards.TryGetValue(key, out AnimatedHudCard card))
                return;

            _activeOrder.RemoveAt(removedIndex);

            if (_player == null || _player.IsDestroyed || !card.IsVisible || !_isConstructed)
            {
                card.HideImmediate();
                SnapStackLayout();
                return;
            }

            card.IsExiting = true;
            float exitBottom = removedIndex == 0
                ? AnimatedHudCard.EntryBottom
                : card.CurrentBottom + 18f;

            _animator.AnimateTo(card, exitBottom, 0f);
            UpdateStackTargets(hasNewKey: false, newlyActivatedKey: default);
        }

        public void ClearAll()
        {
            _animator.Stop();
            _activeOrder.Clear();

            foreach (AnimatedHudCard card in _cards.Values)
            {
                if (card.IsVisible)
                {
                    card.HideImmediate();
                }
            }
        }

        public void Dispose()
        {
            _canvas.OnPlayerCanvasConstructed -= OnCanvasConstructed;
            _animator.Dispose();
            _activeOrder.Clear();
            _canvas.Destroy();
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

        private void UpdateStackTargets(bool hasNewKey, TKey newlyActivatedKey)
        {
            float currentBottom = BaseBottom;
            for (int i = 0; i < _activeOrder.Count; i++)
            {
                TKey activeKey = _activeOrder[i];
                AnimatedHudCard activeCard = _cards[activeKey];

                if ((hasNewKey && _comparer.Equals(activeKey, newlyActivatedKey))
                    || Mathf.Abs(activeCard.TargetBottom - currentBottom) > 0.5f
                    || activeCard.TargetOpacity < 1f)
                {
                    _animator.AnimateTo(activeCard, currentBottom, 1f);
                }

                currentBottom += activeCard.Height + CardGap;
            }
        }

        private void SnapStackLayout()
        {
            float currentBottom = BaseBottom;
            for (int i = 0; i < _activeOrder.Count; i++)
            {
                AnimatedHudCard activeCard = _cards[_activeOrder[i]];
                activeCard.SnapTo(currentBottom, 1f);
                currentBottom += activeCard.Height + CardGap;
            }
        }
    }
}
