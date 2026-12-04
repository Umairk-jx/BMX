using BMX.Gameplay.Race;
using UnityEngine;

namespace BMX.UI.Intro
{
    /// <summary>Binds the intro panel when the race installer has built the race (before the first intro starts).</summary>
    public sealed class IntroBinder : MonoBehaviour
    {
        [SerializeField] private RaceInstaller _race;
        [SerializeField] private IntroView _view;

        private IntroPresenter _presenter;

        private void Start()
        {
            if (_race.IsBuilt) Bind();
            else _race.Built += Bind;
        }

        private void OnDestroy()
        {
            if (_race != null) _race.Built -= Bind;
            _presenter?.Dispose();
        }

        private void Bind()
        {
            _race.Built -= Bind;
            _presenter = new IntroPresenter(_view, _race.Events, _race.Race.RequestStart);
            if (_race.Race.Phase == RacePhase.Intro) _view.Show();
        }
    }
}
