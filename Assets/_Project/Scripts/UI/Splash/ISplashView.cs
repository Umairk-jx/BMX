using UnityEngine;

namespace BMX.UI.Splash
{
    public interface ISplashView
    {
        /// <summary>Null sprites keep what the scene already shows.</summary>
        void Show(Sprite art, Sprite logo);
    }
}
