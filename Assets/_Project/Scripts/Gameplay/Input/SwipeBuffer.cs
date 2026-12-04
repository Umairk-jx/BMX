namespace BMX.Gameplay.Input
{
    public sealed class SwipeBuffer
    {
        private readonly float _lifetime;

        private bool _hasSwipe;
        private SwipeDirection _swipe;
        private float _swipeTime;

        public SwipeBuffer(float lifetime)
        {
            _lifetime = lifetime;
        }

        public void Push(SwipeDirection direction, float time)
        {
            _swipe = direction;
            _swipeTime = time;
            _hasSwipe = true;
        }

        public StuntRequest ConsumeStunt(bool airborne, float time)
        {
            if (!airborne || !IsFresh(time)) return StuntRequest.None;

            _hasSwipe = false;
            return _swipe == SwipeDirection.Up ? StuntRequest.Barspin : StuntRequest.Flip;
        }

        private bool IsFresh(float time)
        {
            if (_hasSwipe && time - _swipeTime > _lifetime) _hasSwipe = false;
            return _hasSwipe;
        }
    }
}
