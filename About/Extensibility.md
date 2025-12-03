# Extending existing code

One of the major advantages of the SignalBus pattern becomes clear when an event (signal) needs to be extended with new fields.\
Let's compare how it works in both approaches.

## Observer Pattern

Suppose your original Observer event looks like this:

```csharp
public event Action<int, Vector3> PlayerDamaged;
```

Now you decide that the event should also provide an specific **AudioClip** that should be played when the player is damaged.\
To support that, the signature must change: 

```csharp
public event Action<int, Vector3, AudioClip> PlayerDamaged;
```

But this change **forces every subscriber in the entire codebase** to update their handler:

```csharp
void OnPlayerDamaged(int damage, Vector3 hitPosition)
{
    ...
}
```

```csharp
void OnPlayerDamaged(int damage, Vector3 hitPosition, AudioClip clip)
{
    ...
}
```

Every class that listens to this event must be modified, even if it doesn’t care about the new **AudioClip**.\
This increases coupling and makes the code harder to maintain.

## SignalBus Pattern

With SignalBus, the original signal looks like this:

```csharp
public struct PlayerDamagedSignal : ISignal
{
    public int Damage;
    public Vector3 HitPosition;
}
```

To extend it, you simply add a new field:

```csharp
public struct PlayerDamagedSignal : ISignal
{
    public int Damage;
    public Vector3 HitPosition;
    public AudioClip Clip;
}
```

**And... that's it.**

- No subscriber breaks.
- No method signatures need to be updated.
- No compiler errors across unrelated files.

Subscribers can decide individually whether to use the new field or ignore it:

```csharp
void OnPlayerDamaged(PlayerDamagedSignal signal)
{
    // Optional:
    if (signal.Clip != null)
        PlaySound(signal.Clip);

    // Or ignore it entirely
}
```

This makes the system:
- scalable
- low-friction
- resistant to breaking changes
- decoupled

and far easier to maintain as the game grows and evolves.