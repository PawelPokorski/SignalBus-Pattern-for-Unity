using UnityEngine;
using SignalBusPattern;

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
