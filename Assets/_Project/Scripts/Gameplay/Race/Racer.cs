using BMX.Gameplay.Bikes;

namespace BMX.Gameplay.Race
{
    /// <summary>A bike taking part in the race, with its start slot.</summary>
    public sealed class Racer
    {
        /// <param name="routeLane">AI lane on the AIRoute (used for recovery); -1 for the player.</param>
        public Racer(Bike bike, StartSlot slot, bool isPlayer, int routeLane = -1)
        {
            Bike = bike;
            Slot = slot;
            IsPlayer = isPlayer;
            RouteLane = routeLane;
        }

        public Bike Bike { get; }
        public StartSlot Slot { get; }
        public bool IsPlayer { get; }
        public int RouteLane { get; }
        /// <summary>Seconds this racer has been down (crashed/knocked); drives AI respawn.</summary>
        public float DownTime { get; internal set; }

        public void ResetToStart()
        {
            DownTime = 0f;
            Bike.Respawn(Slot.Distance, Slot.Lateral);
        }
    }
}
