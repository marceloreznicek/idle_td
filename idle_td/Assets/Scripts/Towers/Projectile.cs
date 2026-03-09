using IdleTD.Core;
using UnityEngine;

namespace IdleTD.Towers
{
    /// <summary>
    /// A projectile fired by a tower toward an IDamageable target.
    /// Moves toward the target and deals damage on arrival.
    /// Self-destructs after hitting or if the target is lost.
    /// Designed for future object pooling (Destroy can be replaced with pool return).
    /// </summary>
    public class Projectile : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float _speed = 10f;

        [Header("Lifetime")]
        [SerializeField] private float _maxLifetime = 5f;

        private IDamageable _target;
        private double _damage;
        private float _lifetime;
        private bool _launched;

        /// <summary>
        /// Initializes the projectile with a target and damage amount.
        /// Called by TowerTargeting after instantiation.
        /// </summary>
        public void Launch(IDamageable target, double damage)
        {
            _target = target;
            _damage = damage;
            _lifetime = 0f;
            _launched = true;
        }

        private void Update()
        {
            if (!_launched) return;

            _lifetime += Time.deltaTime;
            if (_lifetime >= _maxLifetime)
            {
                DestroyProjectile();
                return;
            }

            // Target lost or dead — self-destruct
            if (_target == null || !_target.IsAlive || _target.Transform == null)
            {
                DestroyProjectile();
                return;
            }

            // Move toward target
            Vector3 targetPos = _target.Transform.position;
            Vector3 direction = (targetPos - transform.position).normalized;
            float step = _speed * Time.deltaTime;
            transform.position += direction * step;

            // Rotate to face target
            if (direction != Vector3.zero)
                transform.rotation = Quaternion.LookRotation(direction);

            // Check if close enough to hit
            float distSqr = (targetPos - transform.position).sqrMagnitude;
            float hitThreshold = 0.1f;
            if (distSqr <= hitThreshold * hitThreshold)
            {
                HitTarget();
            }
        }

        private void HitTarget()
        {
            if (_target != null && _target.IsAlive)
            {
                _target.TakeDamage(_damage);
            }

            DestroyProjectile();
        }

        private void DestroyProjectile()
        {
            _launched = false;
            Destroy(gameObject);
        }
    }
}
