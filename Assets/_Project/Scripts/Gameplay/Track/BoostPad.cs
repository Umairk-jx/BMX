using BMX.Gameplay.Bikes;
using UnityEngine;

namespace BMX.Gameplay.Track
{
    /// <summary>D15: fires the bike's nitro when charged, else a small fallback boost (both tuned in NitroSettings).</summary>
    [RequireComponent(typeof(Collider))]
    public sealed class BoostPad : MonoBehaviour, IBikeContact
    {
        public void OnBikeContact(Bike bike) => bike.HitBoostPad();

        private void Reset() => EnsureTrigger();

        private void OnValidate() => EnsureTrigger();

        private void EnsureTrigger()
        {
            if (TryGetComponent(out Collider trigger)) trigger.isTrigger = true;
        }
    }
}
