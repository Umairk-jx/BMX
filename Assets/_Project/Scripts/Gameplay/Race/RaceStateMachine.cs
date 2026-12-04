using BMX.Core.States;

namespace BMX.Gameplay.Race
{
    /// <summary>Race flow (D12): Intro → Racing → Finished | Failed. Transitions are guarded so a race starts and ends only once.</summary>
    public sealed class RaceStateMachine
    {
        private readonly StateMachine<IState> _machine = new StateMachine<IState>();
        private readonly RaceIntroState _intro;
        private readonly RaceRunningState _running;
        private readonly RaceFinishedState _finished;
        private readonly RaceFailedState _failed;

        public RaceStateMachine(RaceController race)
        {
            _intro = new RaceIntroState(race);
            _running = new RaceRunningState(race);
            _finished = new RaceFinishedState(race);
            _failed = new RaceFailedState(race);
        }

        /// <summary>Already updated when a state's Enter raises its event.</summary>
        public RacePhase Phase
        {
            get
            {
                IState current = _machine.Current;
                if (current == _intro) return RacePhase.Intro;
                if (current == _running) return RacePhase.Racing;
                if (current == _finished) return RacePhase.Finished;
                return current == _failed ? RacePhase.Failed : RacePhase.Idle;
            }
        }

        public float RaceTime => _running.Elapsed;
        public RaceFailReason FailReason => _failed.Reason;
        public float FailDistance => _failed.Distance;

        public void Begin() => _machine.ChangeState(_intro);

        /// <summary>Intro → Racing. Ignored in any other phase.</summary>
        public void StartRacing()
        {
            if (Phase == RacePhase.Intro) _machine.ChangeState(_running);
        }

        public void Finish()
        {
            if (Phase == RacePhase.Racing) _machine.ChangeState(_finished);
        }

        public void Fail(RaceFailReason reason)
        {
            if (Phase != RacePhase.Racing) return;

            _failed.Reason = reason;
            _machine.ChangeState(_failed);
        }

        /// <summary>D27: Failed → Racing, continuing the run. Ignored in any other phase.</summary>
        public void Revive()
        {
            if (Phase != RacePhase.Failed) return;

            _running.PrepareResume();
            _machine.ChangeState(_running);
        }

        public void Tick(float deltaTime) => _machine.Tick(deltaTime);
    }
}
