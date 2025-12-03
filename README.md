# SignalBus Pattern for Unity

This repository demonstrates a **SignalBus (event bus) pattern** for Unity compared with a traditional **Observer pattern** implementation.\
 The goal is to provide a lightweight, allocation-friendly way to handle events in Unity projects while keeping performance predictable in high-frequency scenarios like games.\
An additional motivation behind this approach is reducing coupling between components — unlike the classic Observer pattern, it removes the need to reference subjects directly (e.g. `[SerializeField] Subject _subject`), which leads to cleaner, more modular architecture.

---

## Features

- Strongly-typed signals using structs implementing `ISignal`.
- Subscribe / Unsubscribe / Emit events.
- Zero memory allocations during event dispatch (after initial array allocation).
- Supports clearing all listeners globally or per signal type.
- Benchmarked against traditional observer pattern.

## Installation

### 1. Clone the repository:

```bash
git clone https://github.com/PawelPokorski/SignalBus-Pattern-for-Unity.git
```

### 2. Copy the *SignalBusPattern* folder into your Unity project.

## Usage

### 1. Define your signals

```csharp
public struct PlayerDamagedSignal : ISignal
{
    public int Damage;
    public Vector3 HitPosition;
}

public struct PlayerDiedSignal : ISignal
{
    public Vector3 DeathPosition;
}
```

### 2. Subscribe to signals

```csharp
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
```

### 3. Emit signals

```csharp
    SignalBus.Emit(new PlayerDamagedSignal
    {
        Damage = 25,
        HitPosition = transform.position
    });

    SignalBus.Emit(new PlayerDiedSignal
    {
        DeathPosition = transform.position
    });
```

## Sample Implementation

See [SampleImplementation](About/SampleImplementation.md) for side-by-side examples comparing **Observer Pattern** and **SignalBus Pattern** with:
- `Player.cs`
- `HealthUI.cs`
- `AudioManager.cs`

## Performance

The repository includes benchmark scenarios comparing the **Observer Pattern** and **SignalBus Pattern**:
- Game loop simulation
- Combat scenario with 1000 events per frame

See [Performance](About/Performance.md) for detailed results.

## Extensibility

The **SignalBus Pattern** is designed to be easily extended. You can add new signals without modifying existing systems, making it ideal for scalable game architectures. For detailed guidance and examples of extending the system, see [Extensibility](About/Extensibility.md).


## SignalBus API

```csharp
public interface ISignal { }

public static class SignalBus
{
    public static void Subscribe<T>(Action<T> handler) where T : struct, ISignal;
    public static void Unsubscribe<T>(Action<T> handler) where T : struct, ISignal;
    public static void Emit<T>(T signal) where T : struct, ISignal;
    public static void Clear();           // Clear all listeners
    public static void Clear<T>();        // Clear listeners of a specific signal type
    public static int GetListenerCount<T>();
}
```

## License

This project is licensed under the MIT License.