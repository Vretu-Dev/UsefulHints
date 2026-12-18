using System;
using LabApi.Features;
using LabApi.Loader.Features.Plugins;

namespace UsefulHints
{
    public class UsefulHints : Plugin<Config>
    {
        public override string Name => "UsefulHints";
        public override string Description => "Display extra hint like a timers and notifications.";
        public override string Author => "Vretu";
        public override Version Version => new Version(2, 0, 0);
        public override Version RequiredApiVersion { get; } = new Version(LabApiProperties.CompiledVersion);
        public static UsefulHints Instance { get; private set; }

        private bool _hintsRegistered;
        private bool _warningsRegistered;
        private bool _ffWarningRegistered;
        private bool _killCounterRegistered;
        private bool _lastHumanRegistered;
        private bool _mapBroadcastRegistered;
        private bool _roundSummaryRegistered;
        private bool _teammatesRegistered;

        public override void Enable()
        {
            Instance = this;

            if (Config.EnableHints)
            {
                EventHandlers.Entities.SCP096.RegisterEvents();
                EventHandlers.Items.Hints.RegisterEvents();
                _hintsRegistered = true;
            }

            if (Config.EnableWarnings)
            {
                EventHandlers.Items.WarningHints.RegisterEvents();
                _warningsRegistered = true;
            }

            if (Config.EnableFfWarning)
            {
                EventHandlers.Modules.FFWarning.RegisterEvents();
                _ffWarningRegistered = true;
            }

            if (Config.EnableKillCounter)
            {
                EventHandlers.Modules.KillCounter.RegisterEvents();
                _killCounterRegistered = true;
            }

            if (Config.EnableLastHumanBroadcast)
            {
                EventHandlers.Modules.LastHumanBroadcast.RegisterEvents();
                _lastHumanRegistered = true;
            }

            if (Config.EnableMapBroadcast)
            {
                EventHandlers.Modules.Maps.RegisterEvents();
                _mapBroadcastRegistered = true;
            }

            if (Config.EnableRoundSummary)
            {
                EventHandlers.Modules.RoundSummary.RegisterEvents();
                _roundSummaryRegistered = true;
            }

            if (Config.EnableTeammates)
            {
                EventHandlers.Modules.Teammates.RegisterEvents();
                _teammatesRegistered = true;
            }
        }

        public override void Disable()
        {
            if (_hintsRegistered)
            {
                EventHandlers.Entities.SCP096.UnregisterEvents();
                EventHandlers.Items.Hints.UnregisterEvents();
                _hintsRegistered = false;
            }

            if (_warningsRegistered)
            {
                EventHandlers.Items.WarningHints.UnregisterEvents();
                _warningsRegistered = false;
            }

            if (_ffWarningRegistered)
            {
                EventHandlers.Modules.FFWarning.UnregisterEvents();
                _ffWarningRegistered = false;
            }

            if (_killCounterRegistered)
            {
                EventHandlers.Modules.KillCounter.UnregisterEvents();
                _killCounterRegistered = false;
            }

            if (_lastHumanRegistered)
            {
                EventHandlers.Modules.LastHumanBroadcast.UnregisterEvents();
                _lastHumanRegistered = false;
            }

            if (_mapBroadcastRegistered)
            {
                EventHandlers.Modules.Maps.UnregisterEvents();
                _mapBroadcastRegistered = false;
            }

            if (_roundSummaryRegistered)
            {
                EventHandlers.Modules.RoundSummary.UnregisterEvents();
                _roundSummaryRegistered = false;
            }

            if (_teammatesRegistered)
            {
                EventHandlers.Modules.Teammates.UnregisterEvents();
                _teammatesRegistered = false;
            }

            Instance = null;
        }
    }
}
