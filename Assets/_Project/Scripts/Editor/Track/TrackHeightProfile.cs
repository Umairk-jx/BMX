using UnityEngine;

namespace BMX.Editor.Track
{
    /// <summary>
    /// D20 pure height-profile maths for Conform to Ground: fill missed samples, smooth, clamp slope, sample. Arrays are parallel
    /// (distances ascending, metres). Editor only.
    /// </summary>
    public static class TrackHeightProfile
    {
        /// <summary>Fills invalid heights by linear interpolation between valid neighbours (nearest valid at the ends).
        /// Returns the number of valid samples; 0 = nothing filled.</summary>
        public static int FillGaps(float[] distances, float[] heights, bool[] valid)
        {
            int count = 0;
            int previous = -1;
            for (int i = 0; i < heights.Length; i++)
            {
                if (!valid[i]) continue;

                if (previous < 0)
                {
                    for (int j = 0; j < i; j++) heights[j] = heights[i];
                }
                else
                {
                    for (int j = previous + 1; j < i; j++)
                    {
                        float t = Mathf.InverseLerp(distances[previous], distances[i], distances[j]);
                        heights[j] = Mathf.Lerp(heights[previous], heights[i], t);
                    }
                }

                previous = i;
                count++;
            }

            if (previous >= 0)
                for (int j = previous + 1; j < heights.Length; j++) heights[j] = heights[previous];
            return count;
        }

        /// <summary>[1/4, 1/2, 1/4] smoothing, <paramref name="passes"/> times. The first and last heights stay fixed.</summary>
        public static void Smooth(float[] heights, int passes)
        {
            for (int p = 0; p < passes; p++)
            {
                float previous = heights[0];
                for (int i = 1; i < heights.Length - 1; i++)
                {
                    float current = heights[i];
                    heights[i] = 0.25f * previous + 0.5f * current + 0.25f * heights[i + 1];
                    previous = current;
                }
            }
        }

        /// <summary>Limits the slope between neighbours to <paramref name="maxSlopeDegrees"/>: average of a forward and a backward
        /// clamped pass (both obey the limit, so their average does too, and neither direction is favoured).</summary>
        /// <param name="scratch">Same length as <paramref name="heights"/>.</param>
        public static void ClampSlope(float[] distances, float[] heights, float maxSlopeDegrees, float[] scratch)
        {
            int n = heights.Length;
            float grade = Mathf.Tan(Mathf.Clamp(maxSlopeDegrees, 0f, 89f) * Mathf.Deg2Rad);

            for (int i = 0; i < n; i++) scratch[i] = heights[i];
            for (int i = 1; i < n; i++)
            {
                float rise = grade * (distances[i] - distances[i - 1]);
                scratch[i] = Mathf.Clamp(scratch[i], scratch[i - 1] - rise, scratch[i - 1] + rise);
            }

            for (int i = n - 2; i >= 0; i--)
            {
                float rise = grade * (distances[i + 1] - distances[i]);
                heights[i] = Mathf.Clamp(heights[i], heights[i + 1] - rise, heights[i + 1] + rise);
            }

            for (int i = 0; i < n; i++) heights[i] = 0.5f * (heights[i] + scratch[i]);
        }

        /// <summary>Height at a distance, linear between samples, clamped to the ends.</summary>
        public static float Sample(float[] distances, float[] heights, float distance)
        {
            int last = distances.Length - 1;
            if (distance <= distances[0]) return heights[0];
            if (distance >= distances[last]) return heights[last];

            int i = 1;
            while (distances[i] < distance) i++;
            return Mathf.Lerp(heights[i - 1], heights[i], Mathf.InverseLerp(distances[i - 1], distances[i], distance));
        }
    }
}
