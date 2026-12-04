using System;
using BMX.Gameplay.Pickups;
using BMX.Meta.Economy;

namespace BMX.Gameplay.Race
{
    /// <summary>
    /// State of the current run. Run coins are banked only by <see cref="Bank"/> (race finished) into <see cref="Wallet"/>;
    /// <see cref="Forfeit"/> (race failed) closes the run and loses them.
    /// </summary>
    public sealed class RaceSession : ICoinCollector
    {
        private bool _banked;

        public int RunCoins { get; private set; }
        public int BankedCoins { get; private set; }
        public int Knockouts { get; private set; }
        /// <summary>Part of <see cref="RunCoins"/> earned by knockouts.</summary>
        public int KnockoutCoins { get; private set; }
        /// <summary>Stunts landed this run.</summary>
        public int Stunts { get; private set; }
        /// <summary>Stunt score this run (multipliers applied).</summary>
        public int StuntScore { get; private set; }
        /// <summary>Current stunt score multiplier (1 = none).</summary>
        public int ScoreMultiplier { get; private set; } = 1;
        /// <summary>True while coins can still be collected (until banked or forfeited).</summary>
        public bool IsOpen { get; private set; } = true;
        /// <summary>§4.11: receives the banked coins (D8: finish only). Null = nothing persisted. Set by the race installer.</summary>
        public IWallet Wallet { get; set; }
        /// <summary>D24: Racing seconds allowed (0 = off). Kept across <see cref="Reset"/>.</summary>
        public float TimeLimit { get; private set; }
        /// <summary>D24: game time counted in Racing only this run.</summary>
        public float RaceTime { get; private set; }
        public bool HasTimeLimit => TimeLimit > 0f;
        public bool IsOutOfTime => HasTimeLimit && RaceTime >= TimeLimit;
        /// <summary>Whole seconds left, rounded up (0 when off or expired).</summary>
        public int SecondsLeft => HasTimeLimit ? Math.Max(0, (int)Math.Ceiling(TimeLimit - RaceTime)) : 0;

        public event Action Changed;
        /// <summary>Raised once per finished run with the banked amount (the meta wallet subscribes).</summary>
        public event Action<int> CoinsBanked;

        public void AddRunCoins(int amount)
        {
            if (!IsOpen || amount <= 0) return;

            RunCoins += amount;
            Changed?.Invoke();
        }

        /// <summary>Counts a knockout and adds its reward to the run coins (still banked only on finish).</summary>
        public void AddKnockout(int coins)
        {
            if (!IsOpen) return;

            Knockouts++;
            if (coins > 0)
            {
                RunCoins += coins;
                KnockoutCoins += coins;
            }
            Changed?.Invoke();
        }

        /// <summary>Counts a Clean stunt: adds score × <see cref="ScoreMultiplier"/> and run coins. Returns the score awarded (0 if closed).</summary>
        public int AddStunt(int score, int coins)
        {
            if (!IsOpen) return 0;

            int awarded = score > 0 ? score * ScoreMultiplier : 0;
            Stunts++;
            StuntScore += awarded;
            if (coins > 0) RunCoins += coins;
            Changed?.Invoke();
            return awarded;
        }

        /// <summary>Stunt score multiplier hook (×2 pickup). Clamped to at least 1; reset to 1 with the run.</summary>
        public void SetScoreMultiplier(int multiplier) => ScoreMultiplier = multiplier > 1 ? multiplier : 1;

        /// <summary>Closes the run and banks the run coins plus <paramref name="bonus"/> (finish reward, stunt bonus).
        /// Returns the amount banked (0 if already closed).</summary>
        public int Bank(int bonus = 0)
        {
            if (!IsOpen) return 0;

            IsOpen = false;
            _banked = true;
            BankedCoins = RunCoins + (bonus > 0 ? bonus : 0);
            Wallet?.Add(BankedCoins);
            CoinsBanked?.Invoke(BankedCoins);
            Changed?.Invoke();
            return BankedCoins;
        }

        /// <summary>Closes the run without banking.</summary>
        public void Forfeit()
        {
            if (!IsOpen) return;

            IsOpen = false;
            Changed?.Invoke();
        }

        /// <summary>D24: sets the level's limit; zero or negative turns it off.</summary>
        public void SetTimeLimit(float seconds) => TimeLimit = seconds > 0f ? seconds : 0f;

        /// <summary>D27 revive: adds seconds to an active limit (ignored when the limit is off).</summary>
        public void AddTime(float seconds)
        {
            if (HasTimeLimit && seconds > 0f) TimeLimit += seconds;
        }

        /// <summary>D27 revive: reopens a forfeited run; its run coins are kept. Ignored once banked.</summary>
        public void Reopen()
        {
            if (IsOpen || _banked) return;

            IsOpen = true;
            Changed?.Invoke();
        }

        /// <summary>D24: counts <paramref name="deltaTime"/> only in <see cref="RacePhase.Racing"/>. Reports a whole-second change,
        /// or <see cref="RaceTimeStep.Expired"/> once, on the step that reaches the limit.</summary>
        public RaceTimeStep AdvanceRaceTime(RacePhase phase, float deltaTime)
        {
            if (phase != RacePhase.Racing || deltaTime <= 0f) return RaceTimeStep.None;

            bool wasOut = IsOutOfTime;
            int before = SecondsLeft;
            RaceTime += deltaTime;
            if (!HasTimeLimit || wasOut) return RaceTimeStep.None;
            if (IsOutOfTime) return RaceTimeStep.Expired;
            return SecondsLeft != before ? RaceTimeStep.SecondChanged : RaceTimeStep.None;
        }

        public void Reset()
        {
            RaceTime = 0f;
            _banked = false;
            RunCoins = 0;
            BankedCoins = 0;
            Knockouts = 0;
            KnockoutCoins = 0;
            Stunts = 0;
            StuntScore = 0;
            ScoreMultiplier = 1;
            IsOpen = true;
            Changed?.Invoke();
        }
    }
}
