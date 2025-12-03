# Observer Pattern vs SignalBus Pattern

## Player.cs

### Observer Pattern
```csharp
using System;
using UnityEngine;

namespace ObserverPattern
{
    public class Player : MonoBehaviour
    {
        private int _health = 100;

        public event Action<int, Vector3> PlayerDamaged;
        public event Action<Vector3> PlayerDied;

#if UNITY_EDITOR
        public bool Damage;

        private void Update()
        {
            if (Damage)
            {
                Damage = false;
                TakeDamage(25);
            }

            transform.Translate(Vector2.right * Time.deltaTime);
        }
#endif

        public void TakeDamage(int damage)
        {
            _health -= damage;
            PlayerDamaged?.Invoke(damage, transform.position);

            if(_health <= 0)
            {
                PlayerDied?.Invoke(transform.position);
            }
        }
    }
}
```

### SignalBus Pattern
```csharp
using UnityEngine;

namespace SignalBusPattern
{
    public class Player : MonoBehaviour
    {
        private int _health = 100;

#if UNITY_EDITOR
        public bool Damage;

        private void Update()
        {
            if (Damage)
            {
                Damage = false;
                TakeDamage(25);
            }

            transform.Translate(Vector2.right * Time.deltaTime);
        }
#endif

        public void TakeDamage(int damage)
        {
            _health -= damage;

            SignalBus.Emit(new PlayerDamagedSignal
            {
                Damage = damage,
                HitPosition = transform.position,
            });

            if (_health <= 0)
            {
                SignalBus.Emit(new PlayerDiedSignal
                {
                    DeathPosition = transform.position,
                });
            }
        }
    }

    public struct PlayerDamagedSignal : ISignal
    {
        public int Damage;
        public Vector3 HitPosition;
    }

    public struct PlayerDiedSignal : ISignal
    {
        public Vector3 DeathPosition;
    }
}
```

## HealthUI.cs

### Observer Pattern
```csharp
using UnityEngine;

namespace ObserverPattern
{
    public class HealthUI : MonoBehaviour
    {
        [SerializeField] private Player _player;

        private void OnEnable()
        {
            if (_player != null)
            {
                _player.PlayerDamaged += OnPlayerDamaged;
                _player.PlayerDied += OnPlayerDied;
            }
        }

        private void OnDisable()
        {
            if (_player != null)
            {
                _player.PlayerDamaged -= OnPlayerDamaged;
                _player.PlayerDied -= OnPlayerDied;
            }
        }

        void OnPlayerDamaged(int damage, Vector3 hitPosition)
        {
            Debug.Log($"Player took {damage} damage");
        }

        void OnPlayerDied(Vector3 deathPosition)
        {
            Debug.Log("Game Over!");
        }
    }
}
```

### SignalBus Pattern
```csharp
using UnityEngine;

namespace SignalBusPattern
{
    public class HealthUI : MonoBehaviour
    {
        private void OnEnable()
        {
            SignalBus.Subscribe<PlayerDamagedSignal>(OnPlayerDamaged);
            SignalBus.Subscribe<PlayerDiedSignal>(OnPlayerDied);
        }

        void OnDisable()
        {
            SignalBus.Unsubscribe<PlayerDamagedSignal>(OnPlayerDamaged);
            SignalBus.Unsubscribe<PlayerDiedSignal>(OnPlayerDied);
        }

        void OnPlayerDamaged(PlayerDamagedSignal signal)
        {
            Debug.Log($"Player took {signal.Damage} damage");
        }

        void OnPlayerDied(PlayerDiedSignal signal)
        {
            Debug.Log("Game Over!");
        }
    }
}
```

## AudioManager.cs

### Observer Pattern
```csharp
using UnityEngine;

namespace ObserverPattern
{
    public class AudioManager : MonoBehaviour
    {
        [SerializeField] private Player _player;

        private void OnEnable()
        {
            if (_player != null)
            {
                _player.PlayerDamaged += OnPlayerDamaged;
                _player.PlayerDied += OnPlayerDied;
            }
        }

        private void OnDisable()
        {
            if (_player != null)
            {
                _player.PlayerDamaged -= OnPlayerDamaged;
                _player.PlayerDied -= OnPlayerDied;
            }
        }

        void OnPlayerDamaged(int damage, Vector3 hitPosition)
        {
            Debug.Log($"Play hit sound at position {hitPosition}");
        }

        void OnPlayerDied(Vector3 deathPosition)
        {
            Debug.Log($"Play death sound at position {deathPosition}");
        }
    }
}
```

### SignalBus Pattern
```csharp
using UnityEngine;

namespace SignalBusPattern
{
    public class AudioManager : MonoBehaviour
    {
        private void OnEnable()
        {
            SignalBus.Subscribe<PlayerDamagedSignal>(OnPlayerDamaged);
            SignalBus.Subscribe<PlayerDiedSignal>(OnPlayerDied);
        }

        private void OnDisable()
        {
            SignalBus.Unsubscribe<PlayerDamagedSignal>(OnPlayerDamaged);
            SignalBus.Unsubscribe<PlayerDiedSignal>(OnPlayerDied);
        }

        void OnPlayerDamaged(PlayerDamagedSignal signal)
        {
            Debug.Log($"Play hit sound at position {signal.HitPosition}");
        }

        void OnPlayerDied(PlayerDiedSignal signal)
        {
            Debug.Log($"Play death sound at position {signal.DeathPosition}");
        }
    }
}
```