using System;

namespace BMX.UI.Splash
{
    /// <summary>
    /// D27 Splash: shows the art and logo, then calls <c>onFinished</c> once, when both the minimum time has passed and
    /// <c>isReady</c> is true. Ticked by GameRoot with unscaled time. Plain C#, unit-tested.
    /// </summary>
    public sealed class SplashPresenter
    {
        private readonly float _minSeconds;
        private readonly Func<bool> _isReady;
        private readonly Action _onFinished;
        private float _elapsed;

        public SplashPresenter(ISplashView view, SplashSettings settings, Func<bool> isReady, Action onFinished)
        {
            if (view == null) throw new ArgumentNullException(nameof(view));
            if (settings == null) throw new ArgumentNullException(nameof(settings));

            _isReady = isReady ?? throw new ArgumentNullException(nameof(isReady));
            _onFinished = onFinished ?? throw new ArgumentNullException(nameof(onFinished));
            _minSeconds = settings.MinSeconds;
            view.Show(settings.Art, settings.Logo);
        }

        public bool IsFinished { get; private set; }

        public void Tick(float unscaledDeltaTime)
        {
            if (IsFinished) return;

            _elapsed += unscaledDeltaTime;
            if (_elapsed < _minSeconds || !_isReady()) return;

            IsFinished = true;
            _onFinished();
        }
    }
}
