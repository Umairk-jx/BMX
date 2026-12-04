using System;
using BMX.Gameplay.AI;
using BMX.Gameplay.Bikes;
using UnityEngine;

namespace BMX.Gameplay.Race
{
    [Serializable]
    public sealed class AIRacerEntry
    {
        [SerializeField] private AIProfile _profile;
        [SerializeField] private BikeDefinition _bike;
        [SerializeField, Tooltip("Rider colour so AI racers are easy to tell apart.")]
        private Color _tint = Color.white;

        public AIProfile Profile => _profile;
        public BikeDefinition Bike => _bike;
        public Color Tint => _tint;
    }
}
