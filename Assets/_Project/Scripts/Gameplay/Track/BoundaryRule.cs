namespace BMX.Gameplay.Track
{
    /// <summary>
    /// Pure §4.2 boundary rule. Steering already clamps the lateral position to ±halfWidth; inside a fail zone,
    /// reaching the open edge (within <c>edgeTolerance</c>) is off course.
    /// </summary>
    public static class BoundaryRule
    {
        public static bool IsOffCourse(float distance, float lateral, float halfWidth, float edgeTolerance, FailZone[] zones)
        {
            if (zones == null) return false;

            float edge = halfWidth - edgeTolerance;
            for (int i = 0; i < zones.Length; i++)
            {
                FailZone zone = zones[i];
                if (distance < zone.Start || distance > zone.End) continue;

                bool left = zone.Side != BoundarySide.Right && lateral <= -edge;
                bool right = zone.Side != BoundarySide.Left && lateral >= edge;
                if (left || right) return true;
            }

            return false;
        }
    }
}
