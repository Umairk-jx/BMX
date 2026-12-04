using UnityEngine;
using UnityEngine.InputSystem;

namespace BMX.UI.Popups
{
    /// <summary>
    /// One per scene with popups: owns the scene's <see cref="PopupStack"/> and forwards device back to it (Android back arrives
    /// as Escape in the Input System). Binders hand <see cref="Stack"/> to presenters.
    /// </summary>
    public sealed class PopupStackHost : MonoBehaviour
    {
        public PopupStack Stack { get; } = new PopupStack();

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame) Stack.HandleBack();
        }

        private void OnDestroy() => Stack.CloseAll();
    }
}
