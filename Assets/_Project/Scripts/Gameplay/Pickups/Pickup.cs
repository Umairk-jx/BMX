using System;
using BMX.Core.Pooling;
using BMX.Gameplay.Bikes;
using UnityEngine;

namespace BMX.Gameplay.Pickups
{
    /// <summary>
    /// Pooled track pickup. Collectable once per run by the player; hidden (not released) until <see cref="Restore"/>.
    /// Has no Update: idle motion is applied by <see cref="PickupAnimator"/>.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public sealed class Pickup : MonoBehaviour, IBikeContact, IPoolable
    {
        [SerializeField] private PickupEffect _effect;
        [SerializeField, Tooltip("Child holding the visuals. Hidden on collect; spun and bobbed by the PickupAnimator.")]
        private Transform _visual;

        private Collider _trigger;
        private PickupContext _context;
        private Action<Pickup> _onCollected;
        private GameObject _visualObject;
        private Vector3 _visualRestPosition;
        private bool _hasVisual;
        private Vector3 _homePosition;
        private bool _hasHome;

        public bool IsCollected { get; private set; }
        public Collider Trigger => _trigger;
        public int CoinValue => _effect.CoinValue;
        /// <summary>World position of the visual (where feedback should start).</summary>
        public Vector3 VisualPosition => _hasVisual ? _visual.position : transform.position;

        private void Awake()
        {
            TryGetComponent(out _trigger);
            _hasVisual = _visual != null;
            if (!_hasVisual) return;

            _visualObject = _visual.gameObject;
            _visualRestPosition = _visual.localPosition;
        }

        private void OnValidate()
        {
            if (TryGetComponent(out Collider trigger)) trigger.isTrigger = true;
        }

        /// <param name="onCollected">Called once per collection, after the effect is applied.</param>
        public void Init(PickupContext context, Action<Pickup> onCollected)
        {
            _context = context;
            _onCollected = onCollected;
            _homePosition = transform.position;
            _hasHome = true;
            Restore();
        }

        /// <summary>Moves towards <paramref name="target"/> by up to <paramref name="step"/> metres (magnet). Returns the distance left.</summary>
        public float PullTowards(Vector3 target, float step)
        {
            Vector3 position = Vector3.MoveTowards(transform.position, target, step);
            transform.position = position;
            return Vector3.Distance(position, target);
        }

        public void OnBikeContact(Bike bike)
        {
            if (IsCollected || _context == null || bike != _context.Player) return;

            IsCollected = true;
            _effect.Apply(_context);
            SetShown(false);
            _onCollected?.Invoke(this);
        }

        /// <summary>Shows the pickup again at its spawn position (undoes magnet pulls).</summary>
        public void Restore()
        {
            IsCollected = false;
            if (_hasHome) transform.position = _homePosition;
            SetShown(true);
        }

        /// <summary>Idle pose of the visual: rotation plus vertical bob offset (m) from its rest position.</summary>
        public void Animate(Quaternion localRotation, float bob)
        {
            if (!_hasVisual) return;

            _visual.localRotation = localRotation;
            _visual.localPosition = new Vector3(_visualRestPosition.x, _visualRestPosition.y + bob, _visualRestPosition.z);
        }

        public void OnSpawn() => Restore();

        public void OnDespawn()
        {
            _context = null;
            _onCollected = null;
            _hasHome = false;
        }

        private void SetShown(bool shown)
        {
            _trigger.enabled = shown;
            if (_hasVisual) _visualObject.SetActive(shown);
        }
    }
}
