namespace BMX.Gameplay.Bikes
{
    /// <summary>Track element a bike reacts to when its trigger collider touches it (ramps, obstacles, boost pads, pickups).</summary>
    public interface IBikeContact
    {
        void OnBikeContact(Bike bike);
    }
}
