using BenchmarkDotNet.Attributes;

namespace RuntimeAsync.Benchmarks;

/// <summary>
/// The SAME async code measured three ways (see Program.cs for the job definitions):
///   1. .NET 10, compiler-generated state machines   (the previous framework)
///   2. .NET 11, compiler-generated state machines   (new runtime, feature off)
///   3. .NET 11, runtime async                       (runtime-async=on)
/// MemoryDiagnoser reports allocated bytes per operation; the Mean column is CPU/wall time per operation.
/// </summary>
[MemoryDiagnoser]
public class AsyncBenchmarks
{
    // Depth of the async call chain. One value keeps the whole run to a few minutes.
    public int Depth { get; set; } = 10;

    // ---- Scenario 1: chain of async calls where everything completes synchronously --------------------
    // Typical of cached lookups, validation layers, middleware pipelines: lots of async methods,
    // but no real suspension.
    [Benchmark]
    public Task<int> SyncCompletion_DeepChain() => CompletedChain(Depth);

    private static async Task<int> CompletedChain(int depth)
    {
        if (depth == 0) return await CompletedLeaf();
        return 1 + await CompletedChain(depth - 1);
    }

    private static async ValueTask<int> CompletedLeaf()
    {
        await Task.CompletedTask;
        return 1;
    }

    // ---- Scenario 2: chain of async calls where the leaf really suspends -------------------------------
    // Suspension at the bottom forces every frame up the chain to be suspended and resumed.
    [Benchmark]
    public Task<int> RealSuspension_DeepChain() => SuspendingChain(Depth);

    private static async Task<int> SuspendingChain(int depth)
    {
        if (depth == 0)
        {
            await Task.Yield();
            return 1;
        }
        return 1 + await SuspendingChain(depth - 1);
    }

    // ---- Scenario 3: hot loop of small awaits ----------------------------------------------------------
    // A single async method awaiting many already-completed ValueTasks, e.g. reading buffered data.
    [Benchmark]
    public async Task<int> HotLoop_ManySmallAwaits()
    {
        int sum = 0;
        for (int i = 0; i < 1_000; i++)
        {
            sum += await Next(i);
        }
        return sum;
    }

    private static async ValueTask<int> Next(int i)
    {
        await Task.CompletedTask;
        return i & 1;
    }
}
