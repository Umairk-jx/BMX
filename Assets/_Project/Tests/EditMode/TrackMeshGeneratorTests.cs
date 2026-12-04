using System.Collections.Generic;
using BMX.Gameplay.Track;
using NUnit.Framework;
using Unity.Mathematics;
using UnityEditor;
using UnityEngine;
using UnityEngine.Splines;

namespace BMX.Tests
{
    public sealed class TrackMeshGeneratorTests
    {
        private const float HalfWidth = 4f;
        private const float MaxAngle = 4f;
        private const float UVWidth = 8f;
        private static readonly TrackProfileSegment Road = new TrackProfileSegment(-1f, 1f, 0f, 0f, 0, UVWidth);

        private readonly List<Object> _created = new List<Object>();
        private readonly List<Mesh> _chunks = new List<Mesh>();
        private TrackMeshGenerator _generator;

        [SetUp]
        public void SetUp() => _generator = new TrackMeshGenerator();

        [TearDown]
        public void TearDown()
        {
            for (int i = 0; i < _chunks.Count; i++) Object.DestroyImmediate(_chunks[i]);
            for (int i = 0; i < _created.Count; i++) Object.DestroyImmediate(_created[i]);
            _chunks.Clear();
            _created.Clear();
        }

        [Test]
        public void Straight_SamplesEveryMaxStep_FlatUpFacingRoad()
        {
            SplineContainer container = Container(Linear(new float3(0f, 0f, 0f)), Linear(new float3(0f, 0f, 40f)));
            _generator.Generate(container, Profile(5f, 50f, Road), HalfWidth, _chunks);

            Assert.AreEqual(9, _generator.SampleDistances.Count);
            Assert.AreEqual(1, _chunks.Count);
            Mesh mesh = _chunks[0];
            Assert.AreEqual(18, mesh.vertexCount);
            Assert.AreEqual(48, mesh.GetTriangles(0).Length);
            foreach (Vector3 normal in mesh.normals) Assert.AreEqual(1f, Vector3.Dot(normal, Vector3.up), 1e-3f);
            Assert.AreEqual(-HalfWidth, mesh.bounds.min.x, 1e-3f);
            Assert.AreEqual(HalfWidth, mesh.bounds.max.x, 1e-3f);
            Assert.AreEqual(40f, mesh.bounds.max.z, 0.05f);
        }

        [Test]
        public void TightCurve_AddsSamples_HeadingStepWithinMaxAngle()
        {
            const float radius = 10f;
            const float handle = radius * 0.5523f;
            SplineContainer curve = Container(
                Broken(new float3(0f, 0f, 0f), new float3(0f, 0f, -handle), new float3(0f, 0f, handle), quaternion.identity),
                Broken(new float3(radius, 0f, radius), new float3(-handle, 0f, 0f), new float3(handle, 0f, 0f), quaternion.identity));
            _generator.Generate(curve, Profile(5f, 50f, Road), HalfWidth, _chunks);

            Assert.GreaterOrEqual(_generator.SampleDistances.Count, Mathf.CeilToInt(90f / MaxAngle));
            Assert.LessOrEqual(MaxHeadingStep(_chunks[0]), MaxAngle * 1.5f);
        }

        [Test]
        public void HillCrest_RefinesOverTheCrest_NormalsFaceUp()
        {
            SplineContainer hill = Container(
                Smooth(new float3(0f, 0f, 0f)), Smooth(new float3(0f, 6f, 20f)), Smooth(new float3(0f, 0f, 40f)));
            _generator.Generate(hill, Profile(10f, 100f, Road), HalfWidth, _chunks);

            Assert.Greater(_generator.SampleDistances.Count, Mathf.CeilToInt(_generator.Length / 10f) + 1);
            Assert.LessOrEqual(MaxHeadingStep(_chunks[0]), MaxAngle * 1.5f);
            foreach (Vector3 normal in _chunks[0].normals) Assert.Greater(normal.y, 0.85f);
        }

        [Test]
        public void Bank_FromSplineUpVector_TiltsRoad()
        {
            const float bank = 30f;
            var tangent = new float3(0f, 0f, 13f);
            SplineContainer banked = Container(
                Broken(new float3(0f, 0f, 0f), -tangent, tangent, quaternion.identity),
                Broken(new float3(0f, 0f, 40f), -tangent, tangent, quaternion.Euler(0f, 0f, math.radians(bank))));
            _generator.Generate(banked, Profile(10f, 50f, Road), HalfWidth, _chunks);

            Vector3[] vertices = _chunks[0].vertices;
            Vector3 left = vertices[vertices.Length - 2];
            Vector3 right = vertices[vertices.Length - 1];
            float angle = Mathf.Atan2(right.y - left.y, right.x - left.x) * Mathf.Rad2Deg;
            Assert.AreEqual(bank, angle, 2f);
            Assert.AreEqual(0f, vertices[1].y - vertices[0].y, 1e-3f);
            Assert.GreaterOrEqual(_generator.SampleDistances.Count, Mathf.CeilToInt(bank / MaxAngle) + 1);
        }

        [Test]
        public void WidthChange_FollowsProvider_AndRefines()
        {
            SplineContainer container = Container(Linear(new float3(0f, 0f, 0f)), Linear(new float3(0f, 0f, 40f)));
            _generator.Generate(container, Profile(10f, 50f, Road), d => 2f + d / 40f * 2f, _chunks);

            Vector3[] vertices = _chunks[0].vertices;
            Assert.AreEqual(2f, vertices[1].x, 1e-2f);
            Assert.AreEqual(4f, vertices[vertices.Length - 1].x, 1e-2f);
            Assert.GreaterOrEqual(_generator.SampleDistances.Count, 9);
        }

        [Test]
        public void ChunkSplit_At50m_OwnBounds_SubmeshPerMaterial()
        {
            var curb = new TrackProfileSegment(1f, 1.3f, 0.1f, 0.1f, 1, 1f);
            SplineContainer container = Container(Linear(new float3(0f, 0f, 0f)), Linear(new float3(0f, 0f, 120f)));
            _generator.Generate(container, Profile(5f, 50f, Road, curb), HalfWidth, _chunks);

            Assert.AreEqual(3, _chunks.Count);
            Assert.AreEqual(0f, _chunks[0].bounds.min.z, 0.05f);
            Assert.AreEqual(50f, _chunks[0].bounds.max.z, 0.05f);
            Assert.AreEqual(50f, _chunks[1].bounds.min.z, 0.05f);
            Assert.AreEqual(100f, _chunks[1].bounds.max.z, 0.05f);
            Assert.AreEqual(120f, _chunks[2].bounds.max.z, 0.05f);
            foreach (Mesh chunk in _chunks)
            {
                Assert.AreEqual(2, chunk.subMeshCount);
                Assert.Greater(chunk.GetTriangles(1).Length, 0);
            }
            Assert.AreEqual(HalfWidth + 0.3f, _chunks[0].bounds.max.x, 1e-3f);
        }

        [Test]
        public void UVs_MetreBasedV_ContinuousAcrossChunks()
        {
            SplineContainer container = Container(Linear(new float3(0f, 0f, 0f)), Linear(new float3(0f, 0f, 120f)));
            _generator.Generate(container, Profile(5f, 50f, Road), HalfWidth, _chunks);

            for (int c = 0; c < _chunks.Count; c++)
            {
                Vector2[] uv = _chunks[c].uv;
                for (int i = 2; i < uv.Length; i += 2) Assert.Greater(uv[i].y, uv[i - 2].y);
                Assert.AreEqual(HalfWidth * 2f / UVWidth, uv[1].x, 1e-3f);
                if (c == 0) continue;

                Vector2[] previous = _chunks[c - 1].uv;
                Assert.AreEqual(previous[previous.Length - 1].y, uv[1].y, 1e-4f);
            }

            Vector2[] first = _chunks[0].uv;
            Assert.AreEqual(50f / UVWidth, first[first.Length - 1].y, 1e-2f);
        }

        /// <summary>Largest heading change (deg) between consecutive road-centre segments of a single-strip mesh.</summary>
        private static float MaxHeadingStep(Mesh mesh)
        {
            Vector3[] v = mesh.vertices;
            float max = 0f;
            Vector3 previous = Vector3.zero;
            for (int ring = 1; ring < v.Length / 2; ring++)
            {
                Vector3 a = (v[(ring - 1) * 2] + v[(ring - 1) * 2 + 1]) * 0.5f;
                Vector3 b = (v[ring * 2] + v[ring * 2 + 1]) * 0.5f;
                Vector3 heading = (b - a).normalized;
                if (ring > 1) max = Mathf.Max(max, Vector3.Angle(previous, heading));
                previous = heading;
            }
            return max;
        }

        private SplineContainer Container(params (BezierKnot Knot, TangentMode Mode)[] knots)
        {
            var go = new GameObject("TestTrack");
            _created.Add(go);
            SplineContainer container = go.AddComponent<SplineContainer>();
            var spline = new Spline();
            for (int i = 0; i < knots.Length; i++) spline.Add(knots[i].Knot, knots[i].Mode);
            container.Spline = spline;
            return container;
        }

        private static (BezierKnot, TangentMode) Linear(float3 position) => (new BezierKnot(position), TangentMode.Linear);

        private static (BezierKnot, TangentMode) Smooth(float3 position) => (new BezierKnot(position), TangentMode.AutoSmooth);

        private static (BezierKnot, TangentMode) Broken(float3 position, float3 tangentIn, float3 tangentOut, quaternion rotation) =>
            (new BezierKnot(position, tangentIn, tangentOut, rotation), TangentMode.Broken);

        private TrackProfile Profile(float maxStep, float chunkLength, params TrackProfileSegment[] segments)
        {
            var profile = ScriptableObject.CreateInstance<TrackProfile>();
            _created.Add(profile);
            var serialized = new SerializedObject(profile);
            serialized.FindProperty("_maxSampleStep").floatValue = maxStep;
            serialized.FindProperty("_maxAnglePerStep").floatValue = MaxAngle;
            serialized.FindProperty("_chunkLength").floatValue = chunkLength;
            SerializedProperty array = serialized.FindProperty("_segments");
            array.arraySize = segments.Length;
            for (int i = 0; i < segments.Length; i++)
            {
                SerializedProperty element = array.GetArrayElementAtIndex(i);
                element.FindPropertyRelative("_fromAcross").floatValue = segments[i].FromAcross;
                element.FindPropertyRelative("_toAcross").floatValue = segments[i].ToAcross;
                element.FindPropertyRelative("_fromHeight").floatValue = segments[i].FromHeight;
                element.FindPropertyRelative("_height").floatValue = segments[i].Height;
                element.FindPropertyRelative("_materialIndex").intValue = segments[i].MaterialIndex;
                element.FindPropertyRelative("_uvWidth").floatValue = segments[i].UVWidth;
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return profile;
        }
    }
}
