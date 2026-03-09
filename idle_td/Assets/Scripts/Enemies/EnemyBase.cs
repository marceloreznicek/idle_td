using IdleTD.Core;
using UnityEngine;

namespace IdleTD.Enemies
{
    /// <summary>
    /// Base component for all zombie enemies. Implements IDamageable for tower targeting.
    /// Holds runtime state (HP, wave number, coin reward) and handles death/cleanup.
    /// Requires a Collider for TowerTargeting's Physics.OverlapSphereNonAlloc detection.
    /// Designed for future object pooling (Destroy can be replaced with pool return).
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class EnemyBase : MonoBehaviour, IDamageable
    {
        private static int _nextEntityId = 1;

        private int _entityId;
        private EnemyData _data;
        private double _currentHp;
        private double _maxHp;
        private int _coinReward;
        private int _waveNumber;
        private bool _isDead;

        public int EntityId => _entityId;
        public bool IsAlive => !_isDead && _currentHp > 0;
        public Transform Transform => _isDead ? null : transform;

        public EnemyData Data => _data;
        public double CurrentHp => _currentHp;
        public double MaxHp => _maxHp;
        public int CoinReward => _coinReward;
        public int WaveNumber => _waveNumber;
        public float DamageToGate => _data?.DamageToGate ?? 0f;

        /// <summary>
        /// Initializes the enemy with data and wave-scaled stats.
        /// Called after instantiation (or pool retrieval) by WaveSpawner.
        /// </summary>
        public void Setup(EnemyData data, int waveNumber)
        {
            _entityId = _nextEntityId++;
            _data = data;
            _waveNumber = waveNumber;
            _maxHp = data.GetHpAtWave(waveNumber);
            _currentHp = _maxHp;
            _coinReward = data.CoinReward;
            _isDead = false;
        }

        public void TakeDamage(double damage)
        {
            if (_isDead) return;
            if (damage <= 0) return;

            _currentHp -= damage;

            if (_currentHp <= 0)
            {
                _currentHp = 0;
                Die();
            }
        }

        /// <summary>
        /// Called when the enemy reaches the city gate (row 0).
        /// Publishes EnemyReachedGateEvent and destroys self.
        /// </summary>
        public void ReachGate()
        {
            if (_isDead) return;

            _isDead = true;

            EventBus.Publish(new EnemyReachedGateEvent
            {
                EnemyId = _entityId,
                Damage = _data?.DamageToGate ?? 0f
            });

            DestroyEnemy();
        }

        private void Die()
        {
            if (_isDead) return;

            _isDead = true;

            EventBus.Publish(new EnemyKilledEvent
            {
                EnemyId = _entityId,
                CoinReward = _coinReward,
                WaveNumber = _waveNumber
            });

            DestroyEnemy();
        }

        private void DestroyEnemy()
        {
            Destroy(gameObject);
        }

        /// <summary>
        /// Resets the static entity ID counter. Called on prestige/game restart.
        /// </summary>
        public static void ResetEntityIds()
        {
            _nextEntityId = 1;
        }
    }
}
