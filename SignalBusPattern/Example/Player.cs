using UnityEngine;
using SignalBusPattern;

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
