using System;
using UnityEngine;

namespace BMX.Gameplay.Track
{
    /// <summary>D19 design limits checked by <see cref="TrackValidator"/>. Lives on the TrackProfile; defaults for tracks without one.</summary>
    [Serializable]
    public sealed class TrackValidationLimits
    {
        [SerializeField, Min(0.25f), Tooltip("Distance (m) between checked samples.")]
        private float _sampleStep = 1f;
        [SerializeField, Min(0f), Tooltip("Inner edge folds when the turn radius is below half-width + this (m).")]
        private float _foldMargin = 0.5f;
        [SerializeField, Range(0f, 60f), Tooltip("Steepest slope (deg).")]
        private float _maxSlope = 20f;
        [SerializeField, Range(0f, 60f), Tooltip("Largest bank (deg).")]
        private float _maxBank = 25f;
        [SerializeField, Min(0f), Tooltip("Tightest crest radius (m); tighter crests launch the bike.")]
        private float _minCrestRadius = 20f;
        [SerializeField, Min(0f), Tooltip("Tightest dip radius (m).")]
        private float _minDipRadius = 10f;
        [SerializeField, Min(0f), Tooltip("Largest heading change (deg/m) inside a ramp landing corridor.")]
        private float _maxLandingTurnRate = 1.5f;
        [SerializeField, Min(0f), Tooltip("Extra straight run-out (m) after the longest jump's touchdown.")]
        private float _landingRunout = 8f;

        public float SampleStep => Mathf.Max(0.25f, _sampleStep);
        public float FoldMargin => _foldMargin;
        public float MaxSlope => _maxSlope;
        public float MaxBank => _maxBank;
        public float MinCrestRadius => _minCrestRadius;
        public float MinDipRadius => _minDipRadius;
        public float MaxLandingTurnRate => _maxLandingTurnRate;
        public float LandingRunout => _landingRunout;
    }
}
