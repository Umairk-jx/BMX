using BMX.Gameplay.AI;
using BMX.Gameplay.Pickups;
using BMX.Gameplay.Track;
using UnityEngine;

namespace BMX.Gameplay.Levels
{
    /// <summary>D18: root of a Level_&lt;Name&gt; prefab. Hands the level's gameplay objects to RaceInstaller.
    /// Use the Inspector's Collect button to fill the references from children.</summary>
    public sealed class LevelRoot : MonoBehaviour
    {
        [SerializeField] private TrackPath _track;
        [SerializeField, Tooltip("Must sit on the same GameObject as the TrackPath.")]
        private AIRoute _aiRoute;
        [SerializeField] private FinishLine _finishLine;
        [SerializeField] private Boundary _boundary;
        [SerializeField] private PickupSpawner _pickupSpawner;

        public TrackPath Track => _track;
        public AIRoute AIRoute => _aiRoute;
        public FinishLine FinishLine => _finishLine;
        public Boundary Boundary => _boundary;
        public PickupSpawner PickupSpawner => _pickupSpawner;

        public bool IsComplete =>
            _track != null && _aiRoute != null && _finishLine != null && _boundary != null && _pickupSpawner != null;

#if UNITY_EDITOR
        /// <summary>Editor only: fills every reference from this hierarchy (inactive children included).</summary>
        public void Collect()
        {
            _track = GetComponentInChildren<TrackPath>(true);
            _aiRoute = GetComponentInChildren<AIRoute>(true);
            _finishLine = GetComponentInChildren<FinishLine>(true);
            _boundary = GetComponentInChildren<Boundary>(true);
            _pickupSpawner = GetComponentInChildren<PickupSpawner>(true);
        }

        private void OnValidate()
        {
            if (!IsComplete)
                Debug.LogWarning($"{nameof(LevelRoot)} '{name}': missing references " +
                                 $"(track {_track != null}, AI route {_aiRoute != null}, finish {_finishLine != null}, " +
                                 $"boundary {_boundary != null}, pickups {_pickupSpawner != null}). Use Collect.", this);
            else if (_aiRoute.gameObject != _track.gameObject)
                Debug.LogWarning($"{nameof(LevelRoot)} '{name}': AIRoute must be on the TrackPath's GameObject (it follows its own TrackPath).", this);
        }
#endif
    }
}
