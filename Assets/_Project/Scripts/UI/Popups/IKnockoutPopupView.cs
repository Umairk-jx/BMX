using UnityEngine;

namespace BMX.UI.Popups
{
    public interface IKnockoutPopupView
    {
        void Show(Vector3 worldPosition, int coins);
        void HideAll();
    }
}
