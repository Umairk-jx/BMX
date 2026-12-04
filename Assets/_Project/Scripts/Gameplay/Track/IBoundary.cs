namespace BMX.Gameplay.Track
{
    public interface IBoundary
    {
        /// <summary>True when a rider at this distance / lateral position has left the valid course.</summary>
        bool IsOffCourse(float distance, float lateral);
    }
}
