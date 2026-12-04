using System;
using System.Collections.Generic;
using BMX.Core.States;
using BMX.Gameplay.Race;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BMX.App.Flow
{
    /// <summary>
    /// Loads the race scene and hands its <see cref="RaceInstaller"/> the services before Start (D18: the level comes from
    /// GameRoot.SelectedLevel). Re-entering from Results while the scene is still loaded (in-scene restart) does not reload.
    /// </summary>
    public sealed class RaceState : IState
    {
        private readonly SceneLoader _loader;
        private readonly string _sceneName;
        private readonly Func<RaceServices> _createServices;
        private readonly Action<Scene> _onSceneLoaded;
        private readonly List<GameObject> _roots = new List<GameObject>();
        private RaceInstaller _installer;

        public RaceState(SceneLoader loader, string sceneName, Func<RaceServices> createServices)
        {
            _loader = loader;
            _sceneName = sceneName;
            _createServices = createServices;
            _onSceneLoaded = OnSceneLoaded;
        }

        /// <summary>Raised before <see cref="Ended"/> on a finish.</summary>
        public event Action<RaceResult> Finished;

        /// <summary>Finish or fail.</summary>
        public event Action Ended;

        /// <summary>The race was reset in-scene (restart button / auto-restart).</summary>
        public event Action Restarted;

        public RaceInstaller Installer => _installer;

        public void Enter()
        {
            if (_installer == null) _loader.Load(_sceneName, _onSceneLoaded);
        }

        public void Tick(float deltaTime)
        {
        }

        public void Exit()
        {
        }

        /// <summary>Call before the race scene is replaced (going to another scene or reloading).</summary>
        public void Leave()
        {
            if (_installer == null) return;

            if (_installer.Events != null)
            {
                _installer.Events.RaceFinished -= OnRaceFinished;
                _installer.Events.RaceFailed -= OnRaceFailed;
                _installer.Events.RaceReset -= OnRaceReset;
            }

            _installer = null;
        }

        private void OnSceneLoaded(Scene scene)
        {
            scene.GetRootGameObjects(_roots);
            for (int i = 0; i < _roots.Count && _installer == null; i++)
                _installer = _roots[i].GetComponentInChildren<RaceInstaller>(true);
            _roots.Clear();

            if (_installer == null)
            {
                Debug.LogError($"{nameof(RaceState)}: no {nameof(RaceInstaller)} in scene '{scene.name}'.");
                return;
            }

            _installer.Configure(_createServices());
            if (_installer.Events == null) return; // installer disabled itself in Awake (errors logged)

            _installer.Events.RaceFinished += OnRaceFinished;
            _installer.Events.RaceFailed += OnRaceFailed;
            _installer.Events.RaceReset += OnRaceReset;
        }

        private void OnRaceFinished(RaceResult result)
        {
            Finished?.Invoke(result);
            Ended?.Invoke();
        }

        private void OnRaceFailed(RaceFailReason reason) => Ended?.Invoke();

        private void OnRaceReset() => Restarted?.Invoke();
    }
}
