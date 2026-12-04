using System;
using BMX.Gameplay.Race;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace BMX.Gameplay.Levels
{
    /// <summary>
    /// D18: builds a level, environment first (None / prefab + theme / additive scene made active), then the level prefab,
    /// and reports the <see cref="LevelRoot"/> through a callback. Scene loads complete via AsyncOperation.completed
    /// (no coroutine, nothing per frame). <see cref="Unload"/> destroys / unloads everything and restores lighting.
    /// </summary>
    public sealed class LevelLoader
    {
        private readonly Transform _parent;
        private readonly Action<AsyncOperation> _onSceneLoaded;
        private LevelDefinition _pending;
        private Action<LevelRoot> _onLoaded;
        private LevelRoot _level;
        private GameObject _environment;
        private string _environmentScene;
        private Scene _previousActiveScene;
        private RenderSettingsSnapshot _savedSettings;
        private bool _themeApplied;

        /// <param name="parent">Parent of the level and environment instances; keep it in the race scene.</param>
        public LevelLoader(Transform parent)
        {
            _parent = parent;
            _onSceneLoaded = OnEnvironmentSceneLoaded;
        }

        public bool IsLoading => _pending != null;
        public LevelRoot Current => _level;
        public EnvironmentMode ActiveEnvironment { get; private set; }

        /// <summary>Loads <paramref name="level"/> (replacing any loaded one); <paramref name="onLoaded"/> runs when it is ready.</summary>
        public void Load(LevelDefinition level, Action<LevelRoot> onLoaded)
        {
            if (level == null) throw new ArgumentNullException(nameof(level));
            if (level.LevelPrefab == null) throw new ArgumentException($"Level '{level.name}' has no level prefab.", nameof(level));
            if (IsLoading) throw new InvalidOperationException($"{nameof(LevelLoader)}: a level is already loading.");

            Unload();
            _pending = level;
            _onLoaded = onLoaded;

            EnvironmentMode mode = EnvironmentSelector.Resolve(
                level.EnvironmentMode, level.EnvironmentPrefab != null, !string.IsNullOrEmpty(level.EnvironmentScene));
            if (mode != level.EnvironmentMode)
                Debug.LogWarning($"{nameof(LevelLoader)}: '{level.name}' {level.EnvironmentMode} environment is missing; using None.", level);

            if (mode == EnvironmentMode.AdditiveScene)
            {
                LoadEnvironmentScene(level.EnvironmentScene);
                return;
            }

            if (mode == EnvironmentMode.Prefab)
            {
                _environment = Object.Instantiate(level.EnvironmentPrefab, _parent);
                if (EnvironmentSelector.AppliesTheme(mode, level.Theme != null)) ApplyTheme(_environment, level.Theme);
            }

            ActiveEnvironment = mode;
            InstantiateLevel();
        }

        /// <summary>Destroys the level and environment, restores lighting and unloads the environment scene. Safe to call any time.</summary>
        public void Unload()
        {
            _pending = null;
            _onLoaded = null;

            if (_level != null) Object.Destroy(_level.gameObject);
            if (_environment != null) Object.Destroy(_environment);
            _level = null;
            _environment = null;

            if (_themeApplied)
            {
                _savedSettings.Restore();
                _themeApplied = false;
            }

            UnloadEnvironmentScene();
            ActiveEnvironment = EnvironmentMode.None;
        }

        private void LoadEnvironmentScene(string sceneName)
        {
            AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
            if (operation == null)
            {
                Debug.LogError($"{nameof(LevelLoader)}: environment scene '{sceneName}' could not be loaded (not in the Build Profile scene list?). Using None.");
                ActiveEnvironment = EnvironmentMode.None;
                InstantiateLevel();
                return;
            }

            _environmentScene = sceneName;
            operation.completed += _onSceneLoaded;
        }

        private void OnEnvironmentSceneLoaded(AsyncOperation operation)
        {
            operation.completed -= _onSceneLoaded;
            if (_pending == null)
            {
                UnloadEnvironmentScene();
                return;
            }

            Scene scene = SceneManager.GetSceneByName(_environmentScene);
            if (scene.IsValid() && scene.isLoaded)
            {
                _previousActiveScene = SceneManager.GetActiveScene();
                SceneManager.SetActiveScene(scene);
            }

            ActiveEnvironment = EnvironmentMode.AdditiveScene;
            InstantiateLevel();
        }

        private void InstantiateLevel()
        {
            LevelDefinition level = _pending;
            Action<LevelRoot> onLoaded = _onLoaded;
            _pending = null;
            _onLoaded = null;

            _level = Object.Instantiate(level.LevelPrefab, _parent);
            _level.name = level.LevelPrefab.name;
            onLoaded?.Invoke(_level);
        }

        private void ApplyTheme(GameObject environment, ThemeDefinition theme)
        {
            _savedSettings = RenderSettingsSnapshot.Capture();
            RenderSettingsSnapshot.Apply(theme);
            ThemeApplier.Apply(environment, theme); // the instance is destroyed on Unload, so only lighting needs restoring
            _themeApplied = true;
        }

        private void UnloadEnvironmentScene()
        {
            if (string.IsNullOrEmpty(_environmentScene)) return;

            Scene scene = SceneManager.GetSceneByName(_environmentScene);
            if (!scene.IsValid() || !scene.isLoaded) return; // still loading: OnEnvironmentSceneLoaded unloads it

            if (SceneManager.GetActiveScene() == scene && _previousActiveScene.IsValid() && _previousActiveScene.isLoaded)
                SceneManager.SetActiveScene(_previousActiveScene);
            SceneManager.UnloadSceneAsync(scene);
            _environmentScene = null;
        }
    }
}
