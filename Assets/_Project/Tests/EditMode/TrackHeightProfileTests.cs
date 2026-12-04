using BMX.Editor.Track;
using NUnit.Framework;
using UnityEngine;

namespace BMX.Tests
{
    public sealed class TrackHeightProfileTests
    {
        private const float Tolerance = 1e-4f;

        [Test]
        public void Smooth_OnePass_SpreadsSpike_KeepsEnds()
        {
            float[] heights = { 0f, 0f, 10f, 0f, 0f };

            TrackHeightProfile.Smooth(heights, 1);

            CollectionAssert.AreEqual(new[] { 0f, 2.5f, 5f, 2.5f, 0f }, heights);
        }

        [Test]
        public void Smooth_LeavesLinearRampAndZeroPassesUnchanged()
        {
            float[] ramp = { 0f, 1f, 2f, 3f, 4f };
            TrackHeightProfile.Smooth(ramp, 5);
            CollectionAssert.AreEqual(new[] { 0f, 1f, 2f, 3f, 4f }, ramp);

            float[] spike = { 0f, 9f, 0f };
            TrackHeightProfile.Smooth(spike, 0);
            CollectionAssert.AreEqual(new[] { 0f, 9f, 0f }, spike);
        }

        [Test]
        public void ClampSlope_StepIsLimitedToMaxGrade_Everywhere()
        {
            float[] distances = { 0f, 10f, 20f, 30f, 40f, 50f };
            float[] heights = { 0f, 0f, 0f, 20f, 20f, 20f };

            TrackHeightProfile.ClampSlope(distances, heights, 15f, new float[6]);

            float maxRise = Mathf.Tan(15f * Mathf.Deg2Rad) * 10f;
            for (int i = 1; i < heights.Length; i++)
                Assert.LessOrEqual(Mathf.Abs(heights[i] - heights[i - 1]), maxRise + Tolerance, $"segment {i}");
            Assert.Less(heights[2], 20f);
            Assert.Greater(heights[3], 0f);
        }

        [Test]
        public void ClampSlope_GentleProfile_IsUnchanged_AndSymmetric()
        {
            float[] distances = { 0f, 10f, 20f, 30f };
            float[] gentle = { 0f, 1f, 2f, 1.5f };
            TrackHeightProfile.ClampSlope(distances, gentle, 15f, new float[4]);
            CollectionAssert.AreEqual(new[] { 0f, 1f, 2f, 1.5f }, gentle);

            float[] pit = { 10f, 10f, 0f, 10f, 10f };
            TrackHeightProfile.ClampSlope(new[] { 0f, 1f, 2f, 3f, 4f }, pit, 45f, new float[5]);
            Assert.AreEqual(pit[1], pit[3], Tolerance);
        }

        [Test]
        public void FillGaps_InterpolatesInside_HoldsEnds_CountsValid()
        {
            float[] distances = { 0f, 10f, 20f, 30f, 40f };
            float[] heights = { 99f, 2f, 99f, 6f, 99f };
            bool[] valid = { false, true, false, true, false };

            int count = TrackHeightProfile.FillGaps(distances, heights, valid);

            Assert.AreEqual(2, count);
            CollectionAssert.AreEqual(new[] { 2f, 2f, 4f, 6f, 6f }, heights);
        }

        [Test]
        public void FillGaps_NoValidSample_ReturnsZero()
        {
            float[] heights = { 1f, 2f };

            Assert.AreEqual(0, TrackHeightProfile.FillGaps(new[] { 0f, 1f }, heights, new[] { false, false }));
        }

        [Test]
        public void Sample_InterpolatesAndClamps()
        {
            float[] distances = { 0f, 10f, 20f };
            float[] heights = { 0f, 10f, 0f };

            Assert.AreEqual(5f, TrackHeightProfile.Sample(distances, heights, 5f), Tolerance);
            Assert.AreEqual(5f, TrackHeightProfile.Sample(distances, heights, 15f), Tolerance);
            Assert.AreEqual(0f, TrackHeightProfile.Sample(distances, heights, -3f), Tolerance);
            Assert.AreEqual(0f, TrackHeightProfile.Sample(distances, heights, 30f), Tolerance);
        }
    }
}
