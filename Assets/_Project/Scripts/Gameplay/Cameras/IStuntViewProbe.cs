namespace BMX.Gameplay.Cameras
{
    /// <summary>Line-of-sight test between the rider and the CM_Stunt position (RaycastNonAlloc in the adapter).</summary>
    public interface IStuntViewProbe
    {
        bool IsViewBlocked();
    }
}
