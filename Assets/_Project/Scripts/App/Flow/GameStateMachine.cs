using System;
using BMX.Core.States;
using BMX.Gameplay.Race;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BMX.App.Flow
{
    /// <summary>
    /// App flow (§4.13): Menu (D27 Main Screen) → Race → Results → Menu / Race. Requests are ignored while a scene loads or when
    /// the target scene is not in the Build Profile (returns false).
    /// </summary>
    public sealed class GameStateMachine : IDisposable
    {
        private readonly StateMachine<IState> _machine = new StateMachine<IState>();
        private readonly SceneLoader _loader;
        private readonly AppSceneSettings _scenes;
        private readonly SceneState _menu;
        private readonly RaceState _race;
        private readonly ResultsState _results = new ResultsState();

        public GameStateMachine(
            SceneLoader loader, AppSceneSettings scenes, Func<RaceServices> createRaceServices, Action<Scene> configureMenu)
        {
            _loader = loader;
            _scenes = scenes;
            _menu = new SceneState(loader, scenes.MenuScene, configureMenu);
            _race = new RaceState(loader, scenes.RaceScene, createRaceServices);
            _race.Ended += OnRaceEnded;
            _race.Restarted += OnRaceRestarted;
        }

        public GameStateId Current { get; private set; }

        /// <summary>Null outside the race scene.</summary>
        public RaceInstaller ActiveRace => _race.Installer;

        public event Action<GameStateId> Changed;

        /// <summary>Raised before <see cref="RaceEnded"/> on a finish (GameRoot records progress here).</summary>
        public event Action<RaceResult> RaceFinished
        {
            add => _race.Finished += value;
            remove => _race.Finished -= value;
        }

        /// <summary>Finish or fail (GameRoot saves here).</summary>
        public event Action RaceEnded;

        public bool GoToMenu() => GoToScene(GameStateId.Menu, _menu, _scenes.MenuScene);

        /// <summary>Loads the race scene fresh (also from Race / Results, e.g. next level).</summary>
        public bool StartRace()
        {
            if (!CanChange(_scenes.RaceScene)) return false;

            _race.Leave();
            if (Current == GameStateId.Race)
            {
                _race.Enter();
                return true;
            }

            Change(GameStateId.Race, _race);
            return true;
        }

        public void Tick(float deltaTime) => _machine.Tick(deltaTime);

        public void Dispose()
        {
            _race.Ended -= OnRaceEnded;
            _race.Restarted -= OnRaceRestarted;
            _race.Leave();
        }

        private bool GoToScene(GameStateId id, IState state, string sceneName)
        {
            if (!CanChange(sceneName)) return false;

            _race.Leave();
            Change(id, state);
            return true;
        }

        private bool CanChange(string sceneName)
        {
            if (_loader.IsLoading) return false;
            if (SceneLoader.CanLoad(sceneName)) return true;

            Debug.LogWarning($"{nameof(GameStateMachine)}: scene '{sceneName}' is not in the Build Profile.");
            return false;
        }

        private void Change(GameStateId id, IState state)
        {
            Current = id;
            _machine.ChangeState(state);
            Changed?.Invoke(id);
        }

        private void OnRaceEnded()
        {
            if (Current != GameStateId.Race) return;

            Change(GameStateId.Results, _results);
            RaceEnded?.Invoke();
        }

        private void OnRaceRestarted()
        {
            if (Current == GameStateId.Results) Change(GameStateId.Race, _race);
        }
    }
}
