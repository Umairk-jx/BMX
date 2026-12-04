using BMX.Gameplay.Race;
using UnityEngine;

namespace BMX.UI.Results
{
    /// <summary>Binds the finish banner, Results and Fail screens when the race installer has built the race; Restart calls the installer; Next / Menu use the app navigator (D4 step 36).</summary>
    public sealed class ResultsBinder : MonoBehaviour
    {
        [SerializeField] private RaceInstaller _race;
        [SerializeField] private ResultsView _resultsView;
        [SerializeField] private FailView _failView;
        [SerializeField] private FinishBannerView _finishBanner;

        private ResultsPresenter _results;
        private FailPresenter _fail;

        private void Start()
        {
            if (_race.IsBuilt) Bind();
            else _race.Built += Bind;
        }

        private void OnDestroy()
        {
            if (_race != null) _race.Built -= Bind;
            _results?.Dispose();
            _fail?.Dispose();
        }

        private void Bind()
        {
            _race.Built -= Bind;
            RaceServices services = _race.Services;
            _results = new ResultsPresenter(_resultsView, _finishBanner, _race.Events, _race.Session, _race.RestartRace,
                services?.Navigator, services?.Ads, services?.Wallet);
            _fail = new FailPresenter(_failView, _race.Events, _race.Session, _race.RestartRace, _race.Race,
                services?.Navigator, services?.Ads, services?.Lives);
        }
    }
}
