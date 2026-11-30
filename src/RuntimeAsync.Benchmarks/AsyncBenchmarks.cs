using BenchmarkDotNet.Attributes;

namespace RuntimeAsync.Benchmarks;

/// <summary>
/// The SAME async code measured with and without runtime async (see Program.cs for the job definitions):
///   .NET 10 state machines (previous framework), .NET 11 state machines, .NET 11 runtime async.
/// MemoryDiagnoser reports allocated bytes per operation; Mean is time per operation.
///
/// Every async method still gets a state machine when runtime async is off, whatever it awaits.
/// What differs between scenarios is how much REAL work the awaited task does:
///   * "Cached"  scenarios await Task.CompletedTask: a shared static, already completed. Best case, tests plumbing only.
///   * "NewTask" scenarios await a freshly allocated, already completed task, like real code returning a new Task.
///   * "Suspend" scenarios really suspend and resume on another thread.
/// </summary>
[MemoryDiagnoser]
public class AsyncBenchmarks
{
    // Depth of the async call chain. One value keeps the whole run to a few minutes.
    public int Depth { get; set; } = 10;

    // ---- Chains: Depth nested async calls ---------------------------------------------------------------

    // Best case: the leaf awaits the cached, already-completed Task.CompletedTask.
    [Benchmark]
    public Task<int> Chain_Cached() => CachedChain(Depth);

    private static async Task<int> CachedChain(int depth)
    {
        if (depth == 0)
        {
            await Task.CompletedTask;
            return 1;
        }
        return 1 + await CachedChain(depth - 1);
    }

    // Realistic: the leaf awaits a NEW task (allocated every call), already completed when awaited.
    [Benchmark]
    public Task<int> Chain_NewTask() => NewTaskChain(Depth);

    private static async Task<int> NewTaskChain(int depth)
    {
        if (depth == 0)
        {
            var tcs = new TaskCompletionSource<int>();
            tcs.SetResult(1);
            return await tcs.Task;
        }
        return 1 + await NewTaskChain(depth - 1);
    }

    // Real suspension: the leaf yields to the thread pool, so every frame up the chain suspends and resumes.
    [Benchmark]
    public Task<int> Chain_Suspend() => SuspendChain(Depth);

    private static async Task<int> SuspendChain(int depth)
    {
        if (depth == 0)
        {
            await Task.Yield();
            return 1;
        }
        return 1 + await SuspendChain(depth - 1);
    }

    // ---- Hot loops: one async method awaiting 1,000 small tasks -------------------------------------------

    [Benchmark]
    public async Task<int> Loop_Cached()
    {
        int sum = 0;
        for (int i = 0; i < 1_000; i++)
        {
            await Task.CompletedTask;
            sum += i & 1;
        }
        return sum;
    }

    [Benchmark]
    public async Task<int> Loop_NewTask()
    {
        int sum = 0;
        for (int i = 0; i < 1_000; i++)
        {
            // Values above the small-integer cache, so every call allocates a new Task<int>.
            sum += await Task.FromResult(i + 1_000) & 1;
        }
        return sum;
    }
}
