using System;
using System.Collections.Generic;
using MEC;
using Player = LabApi.Features.Wrappers.Player;

namespace UsefulHints.UI.Core
{
    public sealed class PlayerCoroutineTracker<TKey>
    {
        private readonly Dictionary<(Player, TKey), CoroutineHandle> _activeCoroutines = new Dictionary<(Player, TKey), CoroutineHandle>();
        private readonly List<(Player, TKey)> _removeBuffer = new List<(Player, TKey)>();

        public void Track(Player player, TKey key, CoroutineHandle handle)
        {
            if (player != null && handle.IsRunning)
            {
                _activeCoroutines[(player, key)] = handle;
            }
        }

        public void Untrack(Player player, TKey key)
        {
            if (player != null)
            {
                _activeCoroutines.Remove((player, key));
            }
        }

        public void Cancel(Player player, TKey key)
        {
            if (player == null)
                return;

            if (_activeCoroutines.TryGetValue((player, key), out CoroutineHandle handle))
            {
                if (handle.IsRunning)
                {
                    Timing.KillCoroutines(handle);
                }

                _activeCoroutines.Remove((player, key));
            }
        }

        public void CancelForPlayer(Player player)
        {
            if (player == null || _activeCoroutines.Count == 0)
                return;

            _removeBuffer.Clear();
            foreach (KeyValuePair<(Player, TKey), CoroutineHandle> entry in _activeCoroutines)
            {
                if (entry.Key.Item1 == player)
                {
                    if (entry.Value.IsRunning)
                    {
                        Timing.KillCoroutines(entry.Value);
                    }

                    _removeBuffer.Add(entry.Key);
                }
            }

            for (int i = 0; i < _removeBuffer.Count; i++)
            {
                _activeCoroutines.Remove(_removeBuffer[i]);
            }

            _removeBuffer.Clear();
        }

        public void CancelForPlayer<TState>(
            Player player,
            TState state,
            Func<TKey, bool> filter,
            Action<TState, TKey> onRemoved)
        {
            if (player == null || _activeCoroutines.Count == 0)
                return;

            _removeBuffer.Clear();
            foreach (KeyValuePair<(Player, TKey), CoroutineHandle> entry in _activeCoroutines)
            {
                if (entry.Key.Item1 == player && (filter == null || filter(entry.Key.Item2)))
                {
                    if (entry.Value.IsRunning)
                    {
                        Timing.KillCoroutines(entry.Value);
                    }

                    _removeBuffer.Add(entry.Key);
                }
            }

            for (int i = 0; i < _removeBuffer.Count; i++)
            {
                (Player, TKey) key = _removeBuffer[i];
                _activeCoroutines.Remove(key);
                onRemoved?.Invoke(state, key.Item2);
            }

            _removeBuffer.Clear();
        }

        public void KillAll()
        {
            foreach (CoroutineHandle handle in _activeCoroutines.Values)
            {
                if (handle.IsRunning)
                {
                    Timing.KillCoroutines(handle);
                }
            }

            _activeCoroutines.Clear();
        }
    }
}
