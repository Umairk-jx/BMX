using System;
using UnityEngine;

namespace BMX.Meta.Upgrades
{
    /// <summary>One purchasable level of a branch: its price, the stat it adds, and the optional part model shown from this level on.</summary>
    [Serializable]
    public struct UpgradeStep
    {
        [SerializeField, Min(0), Tooltip("Coins to buy this level.")]
        private int _cost;
        [SerializeField, Tooltip("Added to the branch stat when bought (meaning per branch: see BikeStatsCalculator).")]
        private float _statDelta;
        [SerializeField, Tooltip("Optional part model shown on the bike from this level on (Upgrades preview).")]
        private GameObject _partVisual;

        public UpgradeStep(int cost, float statDelta, GameObject partVisual = null)
        {
            _cost = Mathf.Max(0, cost);
            _statDelta = statDelta;
            _partVisual = partVisual;
        }

        public int Cost => Mathf.Max(0, _cost);
        public float StatDelta => _statDelta;
        public GameObject PartVisual => _partVisual;
    }
}
