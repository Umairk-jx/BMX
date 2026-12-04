using System;
using BMX.Core.States;
using UnityEngine.SceneManagement;

namespace BMX.App.Flow
{
    /// <summary>A state that is just a scene (Menu): entering loads it; its own binder does the rest; <c>onSceneLoaded</c> configures it before Start.</summary>
    public sealed class SceneState : IState
    {
        private readonly SceneLoader _loader;
        private readonly string _sceneName;
        private readonly Action<Scene> _onSceneLoaded;

        public SceneState(SceneLoader loader, string sceneName, Action<Scene> onSceneLoaded = null)
        {
            _loader = loader;
            _sceneName = sceneName;
            _onSceneLoaded = onSceneLoaded;
        }

        public void Enter() => _loader.Load(_sceneName, _onSceneLoaded);

        public void Tick(float deltaTime)
        {
        }

        public void Exit()
        {
        }
    }
}
