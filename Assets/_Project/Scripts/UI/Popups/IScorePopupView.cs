using UnityEngine;

namespace BMX.UI.Popups
{
    /// <summary>Pooled world-anchored popup with a TMP number format (e.g. "BARSPIN!\n+{0}").</summary>
    public interface IScorePopupView
    {
        void Show(Vector3 worldPosition, string format, int value);
    }
}
