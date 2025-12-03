using UnityEngine;
using SignalBusPattern;

public class HealthUI : MonoBehaviour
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
        Debug.Log($"Player took {signal.Damage} damage");
    }

    void OnPlayerDied(PlayerDiedSignal signal)
    {
        Debug.Log("Game Over!");
    }
}
