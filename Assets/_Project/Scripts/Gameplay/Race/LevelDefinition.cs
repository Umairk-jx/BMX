using System.Collections.Generic;
using BMX.Gameplay.Levels;
using UnityEngine;

namespace BMX.Gameplay.Race
{
    /// <summary>Level data: identity, content (D18 level prefab + environment), AI opponents and a two-wide start grid.
    /// Slot 0 = front left, 1 = front right, 2 = second row left, ...</summary>
    [CreateAssetMenu(menuName = "BMX/Race/Level Definition", fileName = "LevelDefinition")]
    public sealed class LevelDefinition : ScriptableObject
    {
        private const int GridColumns = 2;

        [Header("Identity (D18)")]
        [SerializeField, Tooltip("Stable save/progress key, e.g. 'forest_01'. Never change once shipped.")]
        private string _id = "";
        [SerializeField] private string _displayName = "";
        [SerializeField, Min(0), Tooltip("Position in the unlock sequence (0 = first).")]
        private int _unlockOrder;

        [Header("Content (D18)")]
        [SerializeField, Tooltip("Level_<Name> prefab with a LevelRoot. Empty = legacy: the race scene's own track/route/finish/boundary/pickups.")]
        private LevelRoot _levelPrefab;
        [SerializeField] private EnvironmentMode _environmentMode = EnvironmentMode.None;
        [SerializeField, Tooltip("Prefab mode: scenery instantiated before the level.")]
        private GameObject _environmentPrefab;
#if UNITY_EDITOR
        [SerializeField, Tooltip("AdditiveScene mode: environment scene. Must be in the Build Profile scene list.")]
        private UnityEditor.SceneAsset _environmentSceneAsset;
#endif
        [SerializeField, HideInInspector] private string _environmentScene = "";
        [SerializeField, Tooltip("Prefab mode only: skybox, ambient and fog.")]
        private ThemeDefinition _theme;

        [SerializeField] private AIRacerEntry[] _aiRacers = new AIRacerEntry[0];
        [SerializeField, Min(0f), Tooltip("Track distance (m) of the front grid row.")]
        private float _gridFrontDistance = 8f;
        [SerializeField, Min(0.5f), Tooltip("Distance (m) between grid rows.")]
        private float _gridRowSpacing = 3f;
        [SerializeField, Min(0f), Tooltip("Sideways offset (m) of each grid column from the centre.")]
        private float _gridColumnOffset = 1.6f;
        [SerializeField, Min(0), Tooltip("Grid slot of the player (0 = front left). Clamped to the racer count.")]
        private int _playerGridSlot = 3;
        [SerializeField, Tooltip("Off course (fail zone): on = put the rider back on the track centre, off = fail the race (OffTrack).")]
        private bool _returnToTrack;
        [SerializeField, Min(0f), Tooltip("D24: seconds of Racing allowed before the race fails (Out of time). 0 = no limit.")]
        private float _timeLimit;

        [Header("Tutorial (HUD hint)")]
        [SerializeField, Tooltip("Shows the HUD hint panel during the first seconds of Racing.")]
        private bool _isTutorial;
        [SerializeField, TextArea(1, 3)]
        private string _tutorialHint = "Swipe to steer. Hit ramps to jump and do tricks!";
        [SerializeField, Min(0.5f), Tooltip("Seconds of Racing the hint stays on screen.")]
        private float _tutorialHintSeconds = 5f;

        [Header("Rewards")]
        [SerializeField, Tooltip("Coins for finishing 1st, 2nd, ... (positions without an entry get 0).")]
        private int[] _finishRewards = { 100, 60, 40, 20 };
        [SerializeField, Min(0), Tooltip("Bonus coins per Clean stunt, paid on finish.")]
        private int _cleanStuntBonus = 10;

        public string Id => _id;
        public string DisplayName => _displayName;
        public int UnlockOrder => _unlockOrder;
        /// <summary>Null = legacy path (scene references).</summary>
        public LevelRoot LevelPrefab => _levelPrefab;
        public EnvironmentMode EnvironmentMode => _environmentMode;
        public GameObject EnvironmentPrefab => _environmentPrefab;
        /// <summary>Scene name for SceneManager (synced from the SceneAsset in the Editor).</summary>
        public string EnvironmentScene => _environmentScene;
        public ThemeDefinition Theme => _theme;
        public bool ReturnToTrack => _returnToTrack;
        /// <summary>D24: Racing seconds allowed (0 = off).</summary>
        public float TimeLimit => _timeLimit;
        public bool IsTutorial => _isTutorial;
        public string TutorialHint => _tutorialHint;
        public float TutorialHintSeconds => _tutorialHintSeconds;
        public IReadOnlyList<int> FinishRewards => _finishRewards;
        public int CleanStuntBonus => _cleanStuntBonus;

        public LevelIssues Validate() => LevelValidator.Validate(
            _id, _displayName, _unlockOrder, _levelPrefab != null,
            _environmentMode, _environmentPrefab != null, !string.IsNullOrEmpty(_environmentScene), _theme != null);

#if UNITY_EDITOR
        private void OnValidate()
        {
            _environmentScene = _environmentSceneAsset != null ? _environmentSceneAsset.name : "";
            if (_environmentMode != EnvironmentMode.AdditiveScene || _environmentSceneAsset == null) return;

            string path = UnityEditor.AssetDatabase.GetAssetPath(_environmentSceneAsset);
            UnityEditor.EditorBuildSettingsScene[] scenes = UnityEditor.EditorBuildSettings.scenes;
            for (int i = 0; i < scenes.Length; i++)
                if (scenes[i].path == path && scenes[i].enabled) return;

            Debug.LogWarning($"{nameof(LevelDefinition)} '{name}': environment scene '{path}' is not enabled in the Build Profile scene list; " +
                             "it will not load at runtime.", this);
        }
#endif

        public int AICount => _aiRacers.Length;
        public int RacerCount => _aiRacers.Length + 1;
        public int PlayerGridSlot => Mathf.Clamp(_playerGridSlot, 0, RacerCount - 1);

        public AIRacerEntry AIAt(int index) => _aiRacers[index];

        public StartSlot SlotAt(int index)
        {
            int row = index / GridColumns;
            float lateral = (index % GridColumns == 0 ? -1f : 1f) * _gridColumnOffset;
            return new StartSlot(Mathf.Max(0f, _gridFrontDistance - row * _gridRowSpacing), lateral);
        }

        /// <summary>Grid slot of the n-th AI: the slots left after the player's, front to back.</summary>
        public int AISlotIndex(int aiIndex) => aiIndex < PlayerGridSlot ? aiIndex : aiIndex + 1;
    }
}
