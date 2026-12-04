using UnityEngine;

namespace BMX.Gameplay.Cameras
{
    /// <summary>
    /// Frustum test against one injected camera (no Camera.main): a box of <c>margin</c> metres round the point counts as
    /// visible when any part is inside. No camera = nothing is visible. No allocation after construction.
    /// </summary>
    public sealed class CameraFrustumVisibility : IVisibilityTest
    {
        private readonly Camera _camera;
        private readonly Plane[] _planes = new Plane[6];
        private readonly Vector3 _size;

        public CameraFrustumVisibility(Camera camera, float margin)
        {
            _camera = camera;
            _size = Vector3.one * Mathf.Max(0.1f, margin * 2f);
        }

        public void Refresh()
        {
            if (_camera != null) GeometryUtility.CalculateFrustumPlanes(_camera, _planes);
        }

        public bool IsVisible(Vector3 position) =>
            _camera != null && GeometryUtility.TestPlanesAABB(_planes, new Bounds(position, _size));
    }
}
