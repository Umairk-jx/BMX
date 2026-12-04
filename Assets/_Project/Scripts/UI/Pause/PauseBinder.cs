using BMX.Gameplay.Race;
using BMX.UI.Hud;
using BMX.UI.Popups;
using UnityEngine;

namespace BMX.UI.Pause
{
    /// <summary>
    /// Binds the G5 pause popup when the race is built: the HUD's Pause button and app focus loss / app pause (mobile background)
    /// request a pause; the popup lives on the scene's <see cref="PopupStackHost"/>.
    /// </summary>
    public sealed class PauseBinder : MonoBehaviour
    {
        [SerializeField] private RaceInstaller _race;
        [SerializeField, Tooltip("The active Gameplay HUD (its Pause button).")]
        private HudBinder _hud;
        [SerializeField] private PopupStackHost _popups;
        [SerializeField, Tooltip("Popup root (starts inactive).")]
        private PopupView _popup;
        [SerializeField] private PauseView _view;

        private PausePresenter _presenter;

        private void Start()
        {
            if (_race.IsBuilt) Bind();
            else _race.Built += Bind;
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus) _presenter?.RequestPause();
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused) _presenter?.RequestPause();
        }

        private void OnDestroy()
        {
            if (_race != null) _race.Built -= Bind;
            if (_hud != null) _hud.PauseRequested -= OnPauseRequested;
            _presenter?.Dispose();
        }

        private void Bind()
        {
            _race.Built -= Bind;
            if (_popups == null || _popup == null || _view == null)
            {
                Debug.LogWarning($"{nameof(PauseBinder)}: popups, popup or view not assigned; Pause disabled. Run BMX/Setup/Apply Race UI.", this);
                return;
            }

            _presenter = new PausePresenter(_view, _popups.Stack, _popup, _race.Pause, _race.Events, _race.RestartRace,
                _race.Services?.Navigator, _race.Race.Phase == RacePhase.Racing);
            if (_hud != null) _hud.PauseRequested += OnPauseRequested;
        }

        private void OnPauseRequested() => _presenter?.RequestPause();
    }
}
