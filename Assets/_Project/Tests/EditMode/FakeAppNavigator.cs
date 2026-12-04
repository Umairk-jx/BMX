using BMX.Gameplay.Race;

namespace BMX.Tests
{
    /// <summary>Records navigation requests (Menu / Results presenter tests).</summary>
    internal sealed class FakeAppNavigator : IAppNavigator
    {
        public bool HasNextLevel { get; set; }
        public int MenuRequests;
        public int NextRequests;
        public LevelDefinition StartedLevel;
        public int StartRequests;

        public bool GoToMenu()
        {
            MenuRequests++;
            return true;
        }

        public bool StartRace(LevelDefinition level)
        {
            StartRequests++;
            StartedLevel = level;
            return true;
        }

        public bool StartNextRace()
        {
            NextRequests++;
            return true;
        }
    }
}
