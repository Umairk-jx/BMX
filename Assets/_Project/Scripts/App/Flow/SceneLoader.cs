using System;
using System.Collections.Generic;
using BMX.Core.Pooling;
using BMX.Core.Scenes;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BMX.App.Flow
{
    /// <summary>
    /// Loads one scene at a time (single mode) behind the loading screen. Order: show → LoadSceneAsync → sceneLoaded (after Awake,
    /// before Start: <c>onSceneLoaded</c> configures the scene) → wait for every <see cref="ISceneReady"/> → call every
    /// <see cref="IPrewarmable"/> (prewarm hook) → hide → <c>onReady</c>. Ticked by GameRoot.
    /// </summary>
    public sealed class SceneLoader : IDisposable
    {
        /// <summary>Share of the bar for the scene load itself; the rest is the scene building (level load, racers).</summary>
        private const float LoadShare = 0.8f;
        private const float AsyncLoadDone = 0.9f;

        private readonly ILoadingScreen _screen;
        private readonly List<GameObject> _roots = new List<GameObject>();
        private readonly List<ISceneReady> _ready = new List<ISceneReady>();
        private readonly List<ISceneReady> _readyBuffer = new List<ISceneReady>();
        private readonly List<IPrewarmable> _prewarm = new List<IPrewarmable>();
        private readonly List<IPrewarmable> _prewarmBuffer = new List<IPrewarmable>();

        private AsyncOperation _operation;
        private string _sceneName;
        private bool _sceneLoaded;
        private Action<Scene> _onSceneLoaded;
        private Action _onReady;

        /// <param name="screen">Optional.</param>
        public SceneLoader(ILoadingScreen screen)
        {
            _screen = screen;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        public bool IsLoading => _sceneName != null;

        /// <summary>True when <paramref name="sceneName"/> is in the Build Profile scene list.</summary>
        public static bool CanLoad(string sceneName) =>
            !string.IsNullOrEmpty(sceneName) && Application.CanStreamedLevelBeLoaded(sceneName);

        public void Load(string sceneName, Action<Scene> onSceneLoaded = null, Action onReady = null)
        {
            if (IsLoading) throw new InvalidOperationException($"{nameof(SceneLoader)}: '{_sceneName}' is still loading.");
            if (!CanLoad(sceneName)) throw new ArgumentException($"Scene '{sceneName}' is not in the Build Profile.", nameof(sceneName));

            _sceneName = sceneName;
            _sceneLoaded = false;
            _onSceneLoaded = onSceneLoaded;
            _onReady = onReady;
            _ready.Clear();
            _prewarm.Clear();
            _screen?.Show();
            _operation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
        }

        public void Tick()
        {
            if (!IsLoading) return;

            if (!_sceneLoaded)
            {
                _screen?.SetProgress(Mathf.Clamp01(_operation.progress / AsyncLoadDone) * LoadShare);
                return;
            }

            int readyCount = 0;
            for (int i = 0; i < _ready.Count; i++)
                if (_ready[i] == null || _ready[i].IsReady) readyCount++;

            float building = _ready.Count == 0 ? 1f : (float)readyCount / _ready.Count;
            _screen?.SetProgress(LoadShare + (1f - LoadShare) * building);
            if (readyCount < _ready.Count) return;

            for (int i = 0; i < _prewarm.Count; i++) _prewarm[i]?.Prewarm();
            Finish();
        }

        public void Dispose() => SceneManager.sceneLoaded -= OnSceneLoaded;

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (!IsLoading || _sceneLoaded || scene.name != _sceneName) return;

            _sceneLoaded = true;
            scene.GetRootGameObjects(_roots);
            for (int i = 0; i < _roots.Count; i++)
            {
                _roots[i].GetComponentsInChildren(true, _readyBuffer);
                _ready.AddRange(_readyBuffer);
                _roots[i].GetComponentsInChildren(true, _prewarmBuffer);
                _prewarm.AddRange(_prewarmBuffer);
            }

            _roots.Clear();
            _onSceneLoaded?.Invoke(scene);
        }

        private void Finish()
        {
            Action onReady = _onReady;
            _sceneName = null;
            _operation = null;
            _onSceneLoaded = null;
            _onReady = null;
            _ready.Clear();
            _prewarm.Clear();
            _screen?.SetProgress(1f);
            _screen?.Hide();
            onReady?.Invoke();
        }
    }
}
