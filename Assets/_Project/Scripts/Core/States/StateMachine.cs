using System;

namespace BMX.Core.States
{
    public sealed class StateMachine<TState> where TState : class, IState
    {
        public TState Current { get; private set; }

        public event Action<TState> Changed;

        public void ChangeState(TState next)
        {
            if (next == null) throw new ArgumentNullException(nameof(next));
            if (ReferenceEquals(next, Current)) return;

            Current?.Exit();
            Current = next;
            Current.Enter();
            Changed?.Invoke(Current);
        }

        public void Tick(float deltaTime) => Current?.Tick(deltaTime);
    }
}
