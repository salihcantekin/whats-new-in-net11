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

Three scenarios, each measured for time and allocated memory (`[MemoryDiagnoser]`):

1. `SyncCompletion_DeepChain`: 10 nested async calls that all complete synchronously.
2. `RealSuspension_DeepChain`: 10 nested async calls whose leaf really suspends (`Task.Yield`).
3. `HotLoop_ManySmallAwaits`: one method awaiting 1,000 already-completed `ValueTask`s.

Run both commands (about 2.5 minutes together). Each uses short-run settings to keep it quick:

```bash
dotnet run -c Release --framework net11.0 --project src/RuntimeAsync.Benchmarks -- --filter "*"   # .NET 11: state machines vs runtime async
dotnet run -c Release --framework net10.0 --project src/RuntimeAsync.Benchmarks -- --filter "*"   # .NET 10 baseline
```

The two hosts exist because BenchmarkDotNet 0.16 preview is the first version that knows .NET 11, but its generated
async code does not run on .NET 10, so the .NET 10 host uses BenchmarkDotNet 0.15.8.

#### Sample results (shared 4-core cloud VM, so treat as indicative only)

Ratio is runtime async relative to .NET 11 with state machines (lower is better). Two separate runs agreed:

| Scenario | Time ratio | Allocated memory |
|---|---|---|
| Synchronous completion, deep chain | **0.43 - 0.44x** | 216 B -> 0 B |
| Real suspension, deep chain | **0.45x** | about 1.2 KB -> 0.77 KB (0.65x) |
| Hot loop of small awaits | **0.09 - 0.10x** | 72 B -> 0 B |

Absolute times on that VM swung several-fold between runs, so run the benchmarks on your own machine for the numbers
you show in the video. In the first run, .NET 10 and .NET 11 with state machines were close to each other
(for example about 130 ns vs 115 ns for the synchronous chain), so the gains above come from runtime async rather than the
new runtime alone.
