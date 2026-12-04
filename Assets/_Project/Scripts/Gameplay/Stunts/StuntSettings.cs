using System.Collections.Generic;
using UnityEngine;

namespace BMX.Gameplay.Stunts
{
    /// <summary>Stunts available to every rider plus the Rough-landing penalty. Read-only at runtime.</summary>
    [CreateAssetMenu(menuName = "BMX/Stunts/Stunt Settings", fileName = "StuntSettings")]
    public sealed class StuntSettings : ScriptableObject
    {
        [SerializeField, Tooltip("One definition per StuntId (Barspin, Flip).")]
        private StuntDefinition[] _stunts = new StuntDefinition[0];
        [SerializeField, Range(0f, 1f), Tooltip("Fraction of speed lost on a Rough landing.")]
        private float _roughSpeedLoss = 0.25f;
        [SerializeField, Min(0f), Tooltip("Wobble duration (s) after a Rough landing.")]
        private float _roughWobbleDuration = 0.6f;

        public IReadOnlyList<IStunt> Stunts => _stunts;
        public float RoughSpeedLoss => _roughSpeedLoss;
        public float RoughWobbleDuration => _roughWobbleDuration;
    }
}
