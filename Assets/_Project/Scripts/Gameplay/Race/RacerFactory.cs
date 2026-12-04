using System;
using BMX.Gameplay.AI;
using BMX.Gameplay.Bikes;
using BMX.Gameplay.Input;
using BMX.Gameplay.Nitro;
using BMX.Gameplay.Stunts;
using BMX.Gameplay.Track;
using BMX.Meta.Upgrades;
using UnityEngine;
using Object = UnityEngine.Object;

namespace BMX.Gameplay.Race
{
    /// <summary>Instantiates racer bikes from one base prefab, attaches each bike's model (D17: BikeDefinition.ModelPrefab,
    /// else the default model) and injects input strategies and stats. Called once per race load.</summary>
    public sealed class RacerFactory
    {
        private readonly Bike _prefab;
        private readonly BikeVisualRig _defaultModel;
        private readonly Transform _parent;
        private readonly TrackPath _track;
        private readonly AIRoute _route;
        private readonly TrackMarkers _markers;
        private readonly NitroSettings _nitroSettings;
        private readonly StuntSettings _stuntSettings;
        private readonly INitroTrigger _nitroTrigger = new BoostPadNitroTrigger();

        public RacerFactory(Bike prefab, BikeVisualRig defaultModel, Transform parent, TrackPath track, AIRoute route, TrackMarkers markers,
            NitroSettings nitroSettings, StuntSettings stuntSettings)
        {
            _prefab = prefab;
            _defaultModel = defaultModel;
            _parent = parent;
            _track = track;
            _route = route;
            _markers = markers;
            _nitroSettings = nitroSettings;
            _stuntSettings = stuntSettings;
        }

        /// <summary>D26: the player's stats include <paramref name="upgrades"/> (null = base stats); AI always use base stats.</summary>
        public Racer CreatePlayer(BikeDefinition definition, StartSlot slot, Func<Bike, IRiderInput> createInput, IUpgradeService upgrades = null)
        {
            Bike bike = Spawn("PlayerBike", slot, definition);
            bike.Init(definition, BikeStatsCalculator.Calculate(definition, upgrades), _nitroSettings, _stuntSettings, createInput(bike), _nitroTrigger, _track, slot.Distance, slot.Lateral);
            return new Racer(bike, slot, true);
        }

        public Racer CreateAI(AIRacerEntry entry, int aiIndex, StartSlot slot)
        {
            Bike bike = Spawn($"AI_{aiIndex + 1}_{entry.Profile.name}", slot, entry.Bike);
            int lane = aiIndex % Mathf.Max(1, _route.LaneCount);
            var input = new AIRiderInput(entry.Profile, _route, _markers, lane, aiIndex);
            bike.Init(entry.Bike, _nitroSettings, _stuntSettings, input, _nitroTrigger, _track, slot.Distance, slot.Lateral);
            input.Attach(bike);
            if (bike.TryGetComponent(out BikeVisuals visuals)) visuals.SetTint(entry.Tint);
            return new Racer(bike, slot, false, lane);
        }

        private Bike Spawn(string name, StartSlot slot, BikeDefinition definition)
        {
            Pose pose = _track.Evaluate(slot.Distance, slot.Lateral);
            Bike bike = Object.Instantiate(_prefab, pose.position, pose.rotation, _parent);
            bike.name = name;
            if (bike.TryGetComponent(out BikeVisuals visuals))
                visuals.AttachModel(definition.ModelPrefab != null ? definition.ModelPrefab : _defaultModel);
            return bike;
        }
    }
}
