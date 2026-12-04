using System;
using UnityEngine;

namespace BMX.UI.Hud
{
    public interface ICoinFlyer
    {
        /// <summary>Amount carried by a coin icon that reached the HUD counter.</summary>
        event Action<int> Arrived;

        /// <summary>Flies a coin icon from a world position to the counter. May arrive immediately if no icon is free.</summary>
        void Launch(Vector3 worldPosition, int amount);

        /// <summary>Drops all icons in flight without raising <see cref="Arrived"/>.</summary>
        void CancelAll();
    }
}
