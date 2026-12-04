using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Splines;

namespace BMX.Gameplay.Track
{
    /// <summary>
    /// D19: sweeps a <see cref="TrackProfile"/> along a SplineContainer (Editor-time, baked). Cross-sections are placed
    /// adaptively: at most MaxSampleStep apart, closer where heading, slope or bank (spline up vector) changes by more than
    /// MaxAnglePerStep or the half-width changes fast, and always exactly on chunk boundaries. Vertices are in the container's
    /// local space; U = metres across the strip / UV width, V = track distance (m) / UV width, so V is continuous across chunks.
    /// Each chunk (~ChunkLength m) is its own Mesh with its own bounds and one submesh per material index.
    /// Internal buffers are reused between calls. Assumes the container has unit scale.
    /// </summary>
    public sealed class TrackMeshGenerator
    {
        private const float LutSpacing = 0.25f;
        private const int MinLutSamples = 64;
        private const float MinStep = 0.1f;
        private const float MaxHalfWidthDeltaPerStep = 0.25f;
        private const int RefineIterations = 8;
        private const float Epsilon = 1e-3f;
        private const int MaxUInt16Vertices = 65535;

        private readonly List<float> _lutT = new List<float>();
        private readonly List<float> _lutDistance = new List<float>();
        private readonly List<float> _samples = new List<float>();
        private readonly List<Vector3> _positions = new List<Vector3>();
        private readonly List<Vector3> _forwards = new List<Vector3>();
        private readonly List<Vector3> _rights = new List<Vector3>();
        private readonly List<Vector3> _ups = new List<Vector3>();
        private readonly List<float> _halfWidths = new List<float>();
        private readonly List<Vector3> _vertices = new List<Vector3>();
        private readonly List<Vector3> _normals = new List<Vector3>();
        private readonly List<Vector2> _uvs = new List<Vector2>();
        private readonly List<List<int>> _indices = new List<List<int>>();
        private readonly Func<float, float> _constantHalfWidthProvider;
        private float _constantHalfWidth;
        private SplineContainer _container;

        public TrackMeshGenerator() => _constantHalfWidthProvider = _ => _constantHalfWidth;

        /// <summary>Track length (m) of the last generation.</summary>
        public float Length { get; private set; }

        /// <summary>Distances (m) of the cross-sections of the last generation, ascending, first 0, last <see cref="Length"/>.</summary>
        public IReadOnlyList<float> SampleDistances => _samples;

        /// <summary>
        /// Generates the chunk meshes into <paramref name="chunks"/>: existing meshes are cleared and reused, new ones appended,
        /// surplus entries removed from the list (not destroyed; the caller owns them).
        /// </summary>
        /// <param name="halfWidthAt">Road half-width (m) at a track distance (m).</param>
        public void Generate(SplineContainer container, TrackProfile profile, Func<float, float> halfWidthAt, List<Mesh> chunks)
        {
            if (container == null) throw new ArgumentNullException(nameof(container));
            if (profile == null) throw new ArgumentNullException(nameof(profile));
            if (halfWidthAt == null) throw new ArgumentNullException(nameof(halfWidthAt));
            if (chunks == null) throw new ArgumentNullException(nameof(chunks));
            if (profile.Segments.Length == 0) throw new ArgumentException($"Track profile '{profile.name}' has no segments.", nameof(profile));

            _container = container;
            BuildLengthTable();
            Sample(profile, halfWidthAt);
            BuildFrames(halfWidthAt);
            int count = BuildChunks(profile, chunks);
            if (chunks.Count > count) chunks.RemoveRange(count, chunks.Count - count);
        }

        /// <summary>Track frame at <paramref name="distance"/> (m) of the last generation, in the container's local space
        /// (right = up × forward, re-orthonormalised like the mesh). Used to place edge props.</summary>
        public void GetFrame(float distance, out Vector3 position, out Vector3 forward, out Vector3 right, out Vector3 up)
        {
            if (_container == null) throw new InvalidOperationException($"{nameof(TrackMeshGenerator)}: call Generate first.");

            EvaluateFrame(distance, out position, out forward, out up);
            right = Vector3.Cross(up, forward).normalized;
            if (right.sqrMagnitude < 1e-6f) right = Vector3.right;
            up = Vector3.Cross(forward, right).normalized;
        }

        /// <summary>Same as <see cref="Generate(SplineContainer, TrackProfile, Func{float, float}, List{Mesh})"/> with a constant half-width.</summary>
        public void Generate(SplineContainer container, TrackProfile profile, float halfWidth, List<Mesh> chunks)
        {
            _constantHalfWidth = halfWidth;
            Generate(container, profile, _constantHalfWidthProvider, chunks);
        }

        /// <summary>Lateral offset (m) of a profile "across" value: −1..1 scales with the half-width, beyond ±1 adds metres outside the edge.</summary>
        public static float LateralOf(float across, float halfWidth)
        {
            float magnitude = Mathf.Abs(across);
            if (magnitude <= 1f) return across * halfWidth;

            return Mathf.Sign(across) * (halfWidth + magnitude - 1f);
        }

        private void BuildLengthTable()
        {
            _lutT.Clear();
            _lutDistance.Clear();
            float estimate = _container.CalculateLength();
            int count = Mathf.Max(MinLutSamples, Mathf.CeilToInt(estimate / LutSpacing));

            Vector3 previous = _container.EvaluatePosition(0f);
            float distance = 0f;
            for (int i = 0; i <= count; i++)
            {
                float t = (float)i / count;
                Vector3 position = _container.EvaluatePosition(t);
                distance += Vector3.Distance(previous, position);
                previous = position;
                _lutT.Add(t);
                _lutDistance.Add(distance);
            }

            Length = distance;
        }

        private float DistanceToT(float distance)
        {
            if (distance <= 0f) return 0f;
            if (distance >= Length) return 1f;

            int low = 0;
            int high = _lutDistance.Count - 1;
            while (high - low > 1)
            {
                int mid = (low + high) >> 1;
                if (_lutDistance[mid] < distance) low = mid;
                else high = mid;
            }

            float span = _lutDistance[high] - _lutDistance[low];
            float k = span > 0f ? (distance - _lutDistance[low]) / span : 0f;
            return Mathf.Lerp(_lutT[low], _lutT[high], k);
        }

        private void EvaluateFrame(float distance, out Vector3 position, out Vector3 forward, out Vector3 up)
        {
            _container.Evaluate(DistanceToT(distance), out float3 p, out float3 tangent, out float3 upVector);
            Transform space = _container.transform;
            position = space.InverseTransformPoint(p);
            forward = space.InverseTransformDirection(math.normalizesafe(tangent, new float3(0f, 0f, 1f)));
            up = space.InverseTransformDirection(math.normalizesafe(upVector, new float3(0f, 1f, 0f)));
        }

        private void Sample(TrackProfile profile, Func<float, float> halfWidthAt)
        {
            _samples.Clear();
            _samples.Add(0f);
            float maxStep = Mathf.Max(MinStep, profile.MaxSampleStep);
            float maxAngle = Mathf.Max(0.01f, profile.MaxAnglePerStep);
            float chunkLength = Mathf.Max(maxStep, profile.ChunkLength);
            float nextBoundary = chunkLength;
            float distance = 0f;

            while (Length - distance > Epsilon)
            {
                float step = Mathf.Min(maxStep, Mathf.Min(Length - distance, nextBoundary - distance));
                EvaluateFrame(distance, out _, out Vector3 forwardA, out Vector3 upA);
                float halfWidthA = halfWidthAt(distance);

                for (int i = 0; i < RefineIterations && step > MinStep; i++)
                {
                    EvaluateFrame(distance + step, out _, out Vector3 forwardB, out Vector3 upB);
                    float angle = Mathf.Max(Vector3.Angle(forwardA, forwardB), Vector3.Angle(upA, upB));
                    float widthDelta = Mathf.Abs(halfWidthAt(distance + step) - halfWidthA);

                    float scale = 1f;
                    if (angle > maxAngle) scale = Mathf.Min(scale, maxAngle / angle);
                    if (widthDelta > MaxHalfWidthDeltaPerStep) scale = Mathf.Min(scale, MaxHalfWidthDeltaPerStep / widthDelta);
                    if (scale >= 1f) break;

                    step = Mathf.Max(MinStep, step * scale * 0.95f);
                }

                distance += step;
                if (Mathf.Abs(nextBoundary - distance) <= Epsilon) distance = nextBoundary;
                if (Length - distance <= Epsilon) distance = Length;
                while (nextBoundary <= distance + Epsilon) nextBoundary += chunkLength;
                _samples.Add(distance);
            }

            if (_samples.Count > 1) _samples[_samples.Count - 1] = Length;
            else _samples.Add(Length);
        }

        private void BuildFrames(Func<float, float> halfWidthAt)
        {
            _positions.Clear();
            _forwards.Clear();
            _rights.Clear();
            _ups.Clear();
            _halfWidths.Clear();

            for (int i = 0; i < _samples.Count; i++)
            {
                float distance = _samples[i];
                EvaluateFrame(distance, out Vector3 position, out Vector3 forward, out Vector3 up);
                Vector3 right = Vector3.Cross(up, forward).normalized;
                if (right.sqrMagnitude < 1e-6f) right = Vector3.right;
                up = Vector3.Cross(forward, right).normalized;

                _positions.Add(position);
                _forwards.Add(forward);
                _rights.Add(right);
                _ups.Add(up);
                _halfWidths.Add(Mathf.Max(0f, halfWidthAt(distance)));
            }
        }

        /// <summary>Splits the samples at chunk boundaries (boundary rings belong to both chunks). Returns the chunk count.</summary>
        private int BuildChunks(TrackProfile profile, List<Mesh> chunks)
        {
            float chunkLength = Mathf.Max(Mathf.Max(MinStep, profile.MaxSampleStep), profile.ChunkLength);
            float boundary = chunkLength;
            int start = 0;
            int chunk = 0;
            int last = _samples.Count - 1;

            for (int i = 1; i <= last; i++)
            {
                if (i != last && _samples[i] < boundary - Epsilon) continue;

                Mesh mesh;
                if (chunk < chunks.Count)
                {
                    mesh = chunks[chunk];
                }
                else
                {
                    mesh = new Mesh();
                    chunks.Add(mesh);
                }

                FillChunk(mesh, profile, start, i, chunk);
                chunk++;
                start = i;
                while (boundary <= _samples[i] + Epsilon) boundary += chunkLength;
            }

            return chunk;
        }

        private void FillChunk(Mesh mesh, TrackProfile profile, int first, int last, int chunkIndex)
        {
            TrackProfileSegment[] segments = profile.Segments;
            int submeshes = profile.SubmeshCount;
            PrepareBuffers(submeshes);

            for (int ring = first; ring <= last; ring++) AddRing(ring, segments);

            int stride = segments.Length * 2;
            for (int ring = 0; ring < last - first; ring++)
            {
                for (int s = 0; s < segments.Length; s++)
                {
                    int a = ring * stride + s * 2;
                    int b = a + stride;
                    List<int> indices = _indices[segments[s].MaterialIndex];
                    indices.Add(a);
                    indices.Add(b);
                    indices.Add(a + 1);
                    indices.Add(a + 1);
                    indices.Add(b);
                    indices.Add(b + 1);
                }
            }

            mesh.Clear();
            mesh.name = $"TrackChunk_{chunkIndex:00}";
            mesh.indexFormat = _vertices.Count > MaxUInt16Vertices
                ? UnityEngine.Rendering.IndexFormat.UInt32
                : UnityEngine.Rendering.IndexFormat.UInt16;
            mesh.SetVertices(_vertices);
            mesh.SetNormals(_normals);
            mesh.SetUVs(0, _uvs);
            mesh.subMeshCount = submeshes;
            for (int i = 0; i < submeshes; i++) mesh.SetTriangles(_indices[i], i, false);
            mesh.RecalculateBounds();
        }

        private void PrepareBuffers(int submeshes)
        {
            _vertices.Clear();
            _normals.Clear();
            _uvs.Clear();
            while (_indices.Count < submeshes) _indices.Add(new List<int>());
            for (int i = 0; i < _indices.Count; i++) _indices[i].Clear();
        }

        private void AddRing(int ring, TrackProfileSegment[] segments)
        {
            Vector3 position = _positions[ring];
            Vector3 forward = _forwards[ring];
            Vector3 right = _rights[ring];
            Vector3 up = _ups[ring];
            float halfWidth = _halfWidths[ring];
            float distance = _samples[ring];

            for (int s = 0; s < segments.Length; s++)
            {
                TrackProfileSegment segment = segments[s];
                float from = LateralOf(segment.FromAcross, halfWidth);
                float to = LateralOf(segment.ToAcross, halfWidth);
                float rise = segment.Height - segment.FromHeight;

                Vector3 start = position + right * from + up * segment.FromHeight;
                Vector3 end = position + right * to + up * segment.Height;
                Vector3 across = right * (to - from) + up * rise;
                Vector3 normal = across.sqrMagnitude > 1e-8f ? Vector3.Cross(forward, across).normalized : up;
                float width = Mathf.Sqrt((to - from) * (to - from) + rise * rise);
                float uvWidth = segment.UVWidth;
                float v = distance / uvWidth;

                _vertices.Add(start);
                _vertices.Add(end);
                _normals.Add(normal);
                _normals.Add(normal);
                _uvs.Add(new Vector2(0f, v));
                _uvs.Add(new Vector2(width / uvWidth, v));
            }
        }
    }
}
