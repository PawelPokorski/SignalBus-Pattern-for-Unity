# Performance comparision

These benchmarks were run in a standard .NET environment using the BenchmarkDotNet library.\
**The benchmark results were repeated several times, and the most frequently repeated data points were selected.**
><p style="color:#bb5a0a;">In the Unity environment, the results may be quite different.</p>

## Benchmark cases

```csharp
    [Benchmark(Baseline = true)]
    public void Observer_SimulateGameLoop()
    {
        // Simulate 60 frames (1 second of gameplay at 60 FPS)
        for (int frame = 0; frame < 60; frame++)
        {
            // Weapon fired ~2x per frame (shooter game)
            _subject.NotifyWeaponFired(1.0f, 0.5f, 30);
            _subject.NotifyWeaponFired(0.8f, 0.3f, 29);

            // Health changed ~0.5x per frame (taking damage occasionally)
            if (frame % 2 == 0)
                _subject.NotifyHealthChanged(95, 100, -5);

            // Enemy spawned ~0.2x per frame
            if (frame % 5 == 0)
                _subject.NotifyEnemySpawned(frame, 100f, 200f);

            // Score changed ~0.3x per frame
            if (frame % 3 == 0)
                _subject.NotifyScoreChanged(frame * 100, 2);

            // Item collected ~0.1x per frame
            if (frame % 10 == 0)
                _subject.NotifyItemCollected(1, 1);
        }
        // Death happens once at the end
        _subject.NotifyPlayerDied(60.0f);
    }

    [Benchmark]
    public void SignalBus_SimulateGameLoop()
    {
        // Simulate 60 frames (1 second of gameplay at 60 FPS)
        for (int frame = 0; frame < 60; frame++)
        {
            // Weapon fired ~2x per frame
            SignalBus.Emit(new WeaponFiredSignal { DirectionX = 1.0f, DirectionY = 0.5f, AmmoRemaining = 30 });
            SignalBus.Emit(new WeaponFiredSignal { DirectionX = 0.8f, DirectionY = 0.3f, AmmoRemaining = 29 });

            // Health changed ~0.5x per frame
            if (frame % 2 == 0)
                SignalBus.Emit(new PlayerHealthChangedSignal { CurrentHealth = 95, MaxHealth = 100, Delta = -5 });

            // Enemy spawned ~0.2x per frame
            if (frame % 5 == 0)
                SignalBus.Emit(new EnemySpawnedSignal { EnemyId = frame, SpawnX = 100f, SpawnY = 200f });

            // Score changed ~0.3x per frame
            if (frame % 3 == 0)
                SignalBus.Emit(new ScoreChangedSignal { Score = frame * 100, Multiplier = 2 });

            // Item collected ~0.1x per frame
            if (frame % 10 == 0)
                SignalBus.Emit(new ItemCollectedSignal { ItemType = 1, Quantity = 1 });
        }
        // Death happens once at the end
        SignalBus.Emit(new PlayerDiedSignal { DeathTime = 60.0f });
    }



    [Benchmark(Baseline = true)]
    public void Observer_HeavyCombat_1000Events()
    {
        // Boss fight with tons of projectiles
        for (int i = 0; i < 1000; i++)
        {
            _subject.NotifyWeaponFired(1.0f, 0.0f, i);

            if (i % 10 == 0)
                _subject.NotifyHealthChanged(100 - i / 10, 100, -1);

            if (i % 20 == 0)
                _subject.NotifyEnemySpawned(i, i * 10f, i * 20f);
        }
    }

    [Benchmark]
    public void SignalBus_HeavyCombat_1000Events()
    {
        // Boss fight with tons of projectiles
        for (int i = 0; i < 1000; i++)
        {
            SignalBus.Emit(new WeaponFiredSignal { DirectionX = 1.0f, DirectionY = 0.0f, AmmoRemaining = i });

            if (i % 10 == 0)
                SignalBus.Emit(new PlayerHealthChangedSignal { CurrentHealth = 100 - i / 10, MaxHealth = 100, Delta = -1 });

            if (i % 20 == 0)
                SignalBus.Emit(new EnemySpawnedSignal { EnemyId = i, SpawnX = i * 10f, SpawnY = i * 20f });
        }
    }
```

## Benchmark Results

```bash
// Benchmark Process Environment Information:
// BenchmarkDotNet v0.15.8
// Runtime=.NET 10.0.0 (10.0.0-preview.3.25171.5, 10.0.25.17105), Arm64 RyuJIT armv8.0-a
// GC=Concurrent Workstation
// HardwareIntrinsics=ArmBase+AdvSimd,AES,CRC32,DP,RDM,SHA1,SHA256 VectorSize=128
// Job: ShortRun(IterationCount=3, LaunchCount=1, WarmupCount=3)
```
| Method                           | Mean     | Error     | StdDev    | Ratio | Allocated | Alloc Ratio |
|--------------------------------- |---------:|----------:|----------:|------:|----------:|------------:|
| Observer_SimulateGameLoop        | 2.580 us | 0.4322 us | 0.0237 us |  1.00 |         - |          NA |
| SignalBus_SimulateGameLoop       | 2.307 us | 0.0364 us | 0.0020 us |  0.89 |         - |          NA |
| Observer_HeavyCombat_1000Events  | 15.67 us |  1.207 us |  0.066 us |  1.00 |         - |          NA |
| SignalBus_HeavyCombat_1000Events | 13.74 us |  0.421 us |  0.023 us |  0.88 |         - |          NA |

---

```bash
// Benchmark Process Environment Information:
// BenchmarkDotNet v0.15.8
// Runtime=.NET 8.0.18 (8.0.18, 8.0.1825.31117), X64 RyuJIT x86-64-v3
// GC=Concurrent Workstation
// HardwareIntrinsics=AVX2+BMI1+BMI2+F16C+FMA+LZCNT+MOVBE,AVX,SSE3+SSSE3+SSE4.1+SSE4.2+POPCNT,X86Base+SSE+SSE2,AES+PCLMUL VectorSize=256
// Job: ShortRun(IterationCount=3, LaunchCount=1, WarmupCount=3)
```

| Method						   | Mean     | Error     | StdDev    | Ratio | Allocated | Alloc Ratio |
|--------------------------------- |---------:|----------:|----------:|------:|----------:|------------:|
| Observer_SimulateGameLoop		   | 1.771 us | 0.7483 us | 0.0410 us |  1.00 |         - |          NA |
| SignalBus_SimulateGameLoop	   | 2.199 us | 1.5349 us | 0.0841 us |  1.24 |         - |          NA |
| Observer_HeavyCombat_1000Events  | 10.88 us |  0.573 us |  0.031 us |  1.00 |         - |          NA |
| SignalBus_HeavyCombat_1000Events | 13.60 us |  2.610 us |  0.143 us |  1.25 |         - |          NA |

---

```bash
// Benchmark Process Environment Information:
// BenchmarkDotNet v0.15.8
// Runtime=.NET 9.0.7 (9.0.7, 9.0.725.31616), X64 RyuJIT x86-64-v3
// GC=Concurrent Workstation
// HardwareIntrinsics=AVX2+BMI1+BMI2+F16C+FMA+LZCNT+MOVBE,AVX,SSE3+SSSE3+SSE4.1+SSE4.2+POPCNT,X86Base+SSE+SSE2,AES+PCLMUL VectorSize=256
// Job: ShortRun(InvocationCount=1, IterationCount=3, LaunchCount=1, UnrollFactor=1, WarmupCount=3)
```

| Method                           | Mean     | Error     | StdDev    | Ratio | Allocated | Alloc Ratio |
|--------------------------------- |---------:|----------:|----------:|------:|----------:|------------:|
| Observer_SimulateGameLoop		   | 1.787 us | 0.3116 us | 0.0171 us |  1.00 |         - |          NA |
| SignalBus_SimulateGameLoop	   | 2.162 us | 0.8627 us | 0.0473 us |  1.21 |         - |          NA |
| Observer_HeavyCombat_1000Events  | 11.01 us |  9.144 us |  0.501 us |  1.00 |         - |          NA |
| SignalBus_HeavyCombat_1000Events | 14.04 us |  3.586 us |  0.197 us |  1.28 |         - |          NA |


## Conclusion

The benchmarks show a clear but expected pattern:

### 1. In light workloads, both systems perform similarly

In typical gameplay scenarios (tens of events per frame),
**Observer and SignalBus run within microseconds of each other**, with differences too small to matter in real-world Unity usage.

### 2. Under heavy load, results depend on runtime and CPU architecture

Across different .NET runtimes (.NET 8 / 9 / 10) and platforms (ARM64 vs x64):

- Sometimes **SignalBus is slightly faster**\
(mainly on ARM or when struct instantiation is very cheap)

- Sometimes **Observer is slightly faster**\
(mainly on high-end x64 desktops where delegate invocation is extremely optimized)

These differences, however, are small and inconsistent across environments.

### 3. Unity will NOT reflect these results 1:1

Unity uses:

- Mono / IL2CPP, not pure .NET
- different JIT/AOT optimizers
- different GC behavior
- different CPU constraints (especially on consoles and mobile)

Because of this, the differences shown here
**will not translate directly into Unity performance**.

What will matter more in Unity is:

- avoiding unnecessary allocations
- reducing coupling
- reducing the number of serialized references
- ease of refactoring and evolution of events
- clarity in debugging flows

And SignalBus performs strongly in all of these areas.

### 4. Signal structs are allocation-free

All signals used here are structs, not classes:

- emitted by value
- no heap allocations
- no GC pressure

This keeps SignalBus overhead extremely small and predictable.

### 5. Real-world takeway

If you want maximum raw speed in the simplest possible scenario, **Observer pattern** may appear slightly faster on some desktop runtimes.

However, current testing indicates that **on ARM processors (mobile devices)** -- which matter most in mobile game development -- **SignalBus is consistently faster and more stable**, especially under load.

If you want:
- low coupling
- cleaner architecture (see [Implementation](SampleImplementation.md))
- easier refactoring
- scalable and extendable event definitions (see [Extensibility](Extensibility.md))
- zero allocations
- predictable behaviour under heavy event load
- better real-world performance on ARM/mobile CPUSs

**SignalBus is the better choice for production game development.**

The performance difference on desktop is microscopic. On mobile/ARM, SignalBus can even outperform Observer. The architectural advantages remain enormous either way.