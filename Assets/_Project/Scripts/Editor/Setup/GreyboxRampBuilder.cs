using BMX.Gameplay.Track;
using Unity.Mathematics;
using UnityEditor;
using UnityEngine;
using UnityEngine.Splines;

namespace BMX.Editor.Setup
{
    internal static class GreyboxRampBuilder
    {
        private const float HalfWidth = 2f;
        private const float TriggerDepth = 0.5f;
        private const float TriggerHeight = 2f;

        /// <param name="meshFolder">Where the wedge mesh is saved; null = the shared greybox art folder.</param>
        /// <returns>The ramp object (D19 builds add a TrackAnchor to it).</returns>
        public static GameObject Create(
            Transform parent, SplineContainer container, string name, float distance, float faceLength, float lipHeight, Material material,
            string meshFolder = null)
        {
            float t = distance / container.CalculateLength();
            container.Evaluate(t, out float3 position, out float3 tangent, out float3 up);

            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(position, Quaternion.LookRotation(math.normalizesafe(tangent), math.normalizesafe(up)));

            Mesh mesh = BuildWedge(faceLength, lipHeight);
            EditorAssetUtility.SaveMesh(mesh, mesh.name, meshFolder ?? EditorAssetUtility.ArtFolder);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = material;

            BoxCollider trigger = go.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = new Vector3(0f, TriggerHeight * 0.5f, TriggerDepth * 0.5f);
            trigger.size = new Vector3(HalfWidth * 2f, TriggerHeight, TriggerDepth);

            Ramp ramp = go.AddComponent<Ramp>();
            var serialized = new SerializedObject(ramp);
            serialized.FindProperty("_faceLength").floatValue = faceLength;
            serialized.FindProperty("_lipHeight").floatValue = lipHeight;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return go;
        }

        private static Mesh BuildWedge(float length, float height)
        {
            float w = HalfWidth;
            var fl = new Vector3(-w, 0f, 0f);
            var fr = new Vector3(w, 0f, 0f);
            var bl = new Vector3(-w, 0f, length);
            var br = new Vector3(w, 0f, length);
            var tl = new Vector3(-w, height, length);
            var tr = new Vector3(w, height, length);

            var mesh = new Mesh
            {
                name = $"RampWedge_{length:0.#}x{height:0.#}",
                vertices = new[] { fl, tl, tr, fr, br, tr, tl, bl, fl, bl, tl, fr, tr, br },
                triangles = new[] { 0, 1, 2, 0, 2, 3, 4, 5, 6, 4, 6, 7, 8, 9, 10, 11, 12, 13 }
            };
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
