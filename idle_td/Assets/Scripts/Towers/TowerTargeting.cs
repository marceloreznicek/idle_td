using IdleTD.Core;
using UnityEngine;

namespace IdleTD.Towers
{
    /// <summary>
    /// Handles target acquisition and firing for a placed tower.
    /// Finds the closest IDamageable enemy within range each frame
    /// and fires projectiles at the configured rate.
    /// Per GDD: towers auto-target closest zombie in range.
    /// </summary>
    [RequireComponent(typeof(TowerBase))]
    public class TowerTargeting : MonoBehaviour
    {
        [Header("Projectile")]
        [SerializeField] private GameObject _projectilePrefab;

        [Header("Firing")]
        [SerializeField] private Transform _firePoint;

        private TowerBase _tower;
        private float _fireCooldown;
        private IDamageable _currentTarget;

        private static readonly Collider[] _overlapBuffer = new Collider[64];

        private void Awake()
        {
            _tower = GetComponent<TowerBase>();
        }

        private void Update()
        {
            if (_tower.Data == null) return;

            _fireCooldown -= Time.deltaTime;

            UpdateTarget();

            if (_currentTarget != null && _fireCooldown <= 0f)
            {
                Fire();
                _fireCooldown = 1f / _tower.CurrentFireRate;
            }
        }

        private void UpdateTarget()
        {
            // Clear invalid target
            if (_currentTarget != null)
            {
                if (!_currentTarget.IsAlive || _currentTarget.Transform == null)
                {
                    _currentTarget = null;
                }
                else
                {
                    float distToTarget = Vector3.Distance(transform.position, _currentTarget.Transform.position);
                    float range = _tower.CurrentRange * GetCellSize();
                    if (distToTarget > range)
                        _currentTarget = null;
                }
            }

            // Find new target if none
            if (_currentTarget == null)
                _currentTarget = FindClosestEnemy();
        }

        private IDamageable FindClosestEnemy()
        {
            float range = _tower.CurrentRange * GetCellSize();
            int count = Physics.OverlapSphereNonAlloc(transform.position, range, _overlapBuffer);

            IDamageable closest = null;
            float closestDist = float.MaxValue;

            for (int i = 0; i < count; i++)
            {
                var damageable = _overlapBuffer[i].GetComponent<IDamageable>();
                if (damageable == null || !damageable.IsAlive)
                    continue;

                float dist = Vector3.Distance(transform.position, damageable.Transform.position);
                if (dist < closestDist)
                {
                    closestDist = dist;
                    closest = damageable;
                }
            }

            return closest;
        }

        private void Fire()
        {
            if (_projectilePrefab == null || _currentTarget == null)
                return;

            Vector3 spawnPos = _firePoint != null ? _firePoint.position : transform.position;
            var go = Instantiate(_projectilePrefab, spawnPos, Quaternion.identity);
            var projectile = go.GetComponent<Projectile>();

            if (projectile != null)
            {
                projectile.Launch(_currentTarget, _tower.CurrentDamage);
            }
            else
            {
                Destroy(go);
            }
        }

        private float GetCellSize()
        {
            if (ServiceLocator.TryGet<GridManager>(out var grid))
                return grid.CellSize;
            return 1f;
        }

        private void OnDrawGizmosSelected()
        {
            if (_tower == null) _tower = GetComponent<TowerBase>();
            if (_tower == null || _tower.Data == null) return;

            Gizmos.color = new Color(0f, 1f, 0f, 0.25f);
            Gizmos.DrawWireSphere(transform.position, _tower.CurrentRange * GetCellSize());
        }
    }
}
