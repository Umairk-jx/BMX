using UnityEngine;

namespace BMX.Gameplay.Cameras
{
    /// <summary>Whether a world point is on screen. Call <see cref="Refresh"/> once per frame before testing.</summary>
    public interface IVisibilityTest
    {
        void Refresh();
        bool IsVisible(Vector3 position);
    }
}
