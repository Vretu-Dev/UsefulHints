using System;
using System.Collections.Generic;
using LabApi.Events.Arguments.PlayerEvents;
using Player = LabApi.Features.Wrappers.Player;

namespace UsefulHints.UI.Core
{
    public sealed class PlayerUiRegistry<TUi> where TUi : class, IDisposable
    {
        private readonly Dictionary<Player, TUi> _uis = new Dictionary<Player, TUi>();
        private readonly Func<Player, bool, TUi> _factory;
        private readonly Action<Player> _onPlayerLeft;
        private readonly Action _onWaitingForPlayers;
        private readonly Action _onCleanupAll;

        private int _refCount;

        public PlayerUiRegistry(
            Func<Player, bool, TUi> factory,
            Action<Player> onPlayerLeft = null,
            Action onWaitingForPlayers = null,
            Action onCleanupAll = null)
        {
            _factory = factory;
            _onPlayerLeft = onPlayerLeft;
            _onWaitingForPlayers = onWaitingForPlayers;
            _onCleanupAll = onCleanupAll;
        }

        public void Acquire()
        {
            _refCount++;
            if (_refCount > 1)
                return;

            LabApi.Events.Handlers.PlayerEvents.Joined += OnPlayerJoined;
            LabApi.Events.Handlers.PlayerEvents.Left += OnPlayerLeft;
            LabApi.Events.Handlers.ServerEvents.WaitingForPlayers += OnWaitingForPlayers;
            LabApi.Events.Handlers.ServerEvents.RoundRestarted += OnRoundRestarted;

            RegisterExistingPlayers();
        }

        public void Release()
        {
            if (_refCount == 0)
                return;

            _refCount--;
            if (_refCount > 0)
                return;

            LabApi.Events.Handlers.PlayerEvents.Joined -= OnPlayerJoined;
            LabApi.Events.Handlers.PlayerEvents.Left -= OnPlayerLeft;
            LabApi.Events.Handlers.ServerEvents.WaitingForPlayers -= OnWaitingForPlayers;
            LabApi.Events.Handlers.ServerEvents.RoundRestarted -= OnRoundRestarted;

            DisposeAll();
        }

        public TUi GetOrCreate(Player player)
        {
            if (!_uis.TryGetValue(player, out TUi ui))
            {
                ui = _factory(player, false);
                _uis[player] = ui;
            }

            return ui;
        }

        public bool TryGet(Player player, out TUi ui)
        {
            if (player == null)
            {
                ui = null;
                return false;
            }

            return _uis.TryGetValue(player, out ui);
        }

        public IEnumerable<TUi> Values => _uis.Values;

        private void OnPlayerJoined(PlayerJoinedEventArgs ev)
        {
            if (ev.Player == null || ev.Player.IsDestroyed || !ev.Player.IsPlayer)
                return;

            if (!_uis.ContainsKey(ev.Player))
            {
                _uis[ev.Player] = _factory(ev.Player, true);
            }
        }

        private void RegisterExistingPlayers()
        {
            foreach (Player player in Player.ReadyList)
            {
                if (player == null || player.IsDestroyed || !player.IsPlayer || _uis.ContainsKey(player))
                    continue;

                _uis[player] = _factory(player, true);
            }
        }

        private void OnPlayerLeft(PlayerLeftEventArgs ev)
        {
            if (ev.Player == null)
                return;

            _onPlayerLeft?.Invoke(ev.Player);

            if (_uis.TryGetValue(ev.Player, out TUi ui))
            {
                ui.Dispose();
                _uis.Remove(ev.Player);
            }
        }

        private void OnWaitingForPlayers()
        {
            _onWaitingForPlayers?.Invoke();
            RegisterExistingPlayers();
        }

        private void OnRoundRestarted() => DisposeAll();

        private void DisposeAll()
        {
            _onCleanupAll?.Invoke();

            foreach (TUi ui in _uis.Values)
            {
                ui.Dispose();
            }

            _uis.Clear();
        }
    }
}
