# What's new in .NET 11

Runnable examples for a video about .NET 11 (GA, November 2026) and C# 15.
Requires the **.NET 11 SDK**. The benchmarks also need the **.NET 10 runtime** for the baseline.

| Project | Topic | Run |
|---|---|---|
| `src/Unions` | C# 15 union types (`union Pet(Cat, Dog, Bird);`), exhaustive `switch`, result-or-error, JSON | `dotnet run --project src/Unions` |
| `src/ClosedHierarchies` | `closed` classes and exhaustive matching over a hierarchy | `dotnet run --project src/ClosedHierarchies` |
| `src/LabeledBreakContinue` | `break label` / `continue label` instead of flags and `goto` | `dotnet run --project src/LabeledBreakContinue` |
| `src/ExtensionIndexers` | Indexers declared in `extension(...)` blocks (get-only, get/set, multi-parameter) | `dotnet run --project src/ExtensionIndexers` |
| `src/RuntimeAsync.Demo` | Runtime async: live stack trace with and without it | see below |
| `src/RuntimeAsync.Benchmarks` | BenchmarkDotNet: time and allocations with runtime async on and off | see below |

Everything else that changed (collection expression arguments, libraries, SDK/CLI, EF Core, hardware baseline...)
is summarized in [OTHER-CHANGES.md](OTHER-CHANGES.md), without code.

## Runtime async

Runtime async is a compile-time switch: `<Features>runtime-async=on</Features>` in the project file. It no longer needs
`EnablePreviewFeatures` on `net11.0`. The .NET 11 libraries are already built with it; your own code opts in.

### Demo

```bash
dotnet run -c Release --project src/RuntimeAsync.Demo                              # compiler state machines
dotnet run -c Release --project src/RuntimeAsync.Demo -p:UseRuntimeAsyncDemo=true  # runtime async
```

Inside a chain of four nested async calls, `new StackTrace()` shows **17 frames** with state machines
(`MoveNext`, `AsyncMethodBuilderCore.Start`, ...) and **5 frames**, the real call chain, with runtime async.

### Benchmarks (BenchmarkDotNet)

Five scenarios, each measured for time and allocated memory (`[MemoryDiagnoser]`). They differ in how much real work
the awaited task does, because every async method gets a state machine without runtime async, whatever it awaits:

| Scenario | What it does |
|---|---|
| `Chain_Cached` | 10 nested async calls; the leaf awaits the shared, already-completed `Task.CompletedTask`. Best case, plumbing only. |
| `Chain_NewTask` | Same chain, but the leaf awaits a **new** task (`TaskCompletionSource`) every call, like real code. |
| `Chain_Suspend` | Same chain, but the leaf really suspends (`Task.Yield`), so every frame suspends and resumes. |
| `Loop_Cached` | One method awaiting `Task.CompletedTask` 1,000 times. |
| `Loop_NewTask` | One method awaiting `Task.FromResult(...)` 1,000 times, allocating a new task each time. |

Run both commands (about 4 minutes together). Each uses short-run settings to keep it quick:

```bash
dotnet run -c Release --framework net11.0 --project src/RuntimeAsync.Benchmarks -- --filter "*"   # .NET 11: state machines vs runtime async
dotnet run -c Release --framework net10.0 --project src/RuntimeAsync.Benchmarks -- --filter "*"   # .NET 10 baseline
```

The two hosts exist because BenchmarkDotNet 0.16 preview is the first version that knows .NET 11, but its generated
async code does not run on .NET 10, so the .NET 10 host uses BenchmarkDotNet 0.15.8.

#### Sample results (shared 4-core cloud VM, so treat as indicative only)

Time per operation, same VM, same session. "SM" is compiler state machines; ratio is runtime async relative to .NET 11 SM.

| Scenario | .NET 10 SM | .NET 11 SM | .NET 11 runtime async | Ratio | Allocated (11 SM -> 11 RA) |
|---|---|---|---|---|---|
| `Chain_Cached` | 124 ns | 111 ns | 50 ns | 0.45 | 216 B -> 0 B |
| `Chain_NewTask` | 149 ns | 159 ns | 85 ns | 0.54 | 288 B -> 96 B |
| `Chain_Suspend` | 3,591 ns | 2,779 ns | 1,204 ns | 0.44 | 1,185 B -> 768 B |
| `Loop_Cached` | 2,336 ns | 2,407 ns | 455 ns | 0.19 | 72 B -> 0 B |
| `Loop_NewTask` | 12,446 ns | 11,527 ns | 543 ns | 0.05 | 72,072 B -> 0 B |

How to read this:

- For **chains of async calls**, runtime async roughly halves the time and cuts allocations, with or without real suspension.
- The **loop** results are the most dramatic, and also the least typical. .NET 11 recognizes `Task.CompletedTask` and
  `Task.FromResult` as factories and folds them into the await path, so `Loop_NewTask` allocates nothing and the ratio is
  extreme. Real I/O-bound code would not get a 20x gain; the chain scenarios are a fairer picture.
- .NET 10 and .NET 11 with state machines are close to each other, so the gains come from runtime async rather than the new runtime alone.
- This VM is noisy: an earlier run of the same code gave different absolute times and slightly different ratios.
  Run the benchmarks on your own machine for the numbers you show in the video.
