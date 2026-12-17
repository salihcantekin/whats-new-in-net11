using BenchmarkDotNet.Attributes;

namespace RuntimeAsync.Benchmarks;

/* Results
 

| Method        | Job                | Mean        | Ratio | Allocated | Alloc Ratio |
|-------------- |------------------- |------------:|------:|----------:|------------:|
| Chain_Cached  | NET11-RuntimeAsync |    32.81 ns |  0.50 |         - |        0.00 |
| Chain_Cached  | NET11-StateMachine |    65.44 ns |  1.00 |     216 B |        1.00 |
|               |                    |             |       |           |             |
| Chain_NewTask | NET11-RuntimeAsync |    38.97 ns |  0.51 |      96 B |        0.33 |
| Chain_NewTask | NET11-StateMachine |    76.42 ns |  1.00 |     288 B |        1.00 |
|               |                    |             |       |           |             |
| Chain_Suspend | NET11-RuntimeAsync |   297.86 ns |  0.30 |     768 B |        0.66 |
| Chain_Suspend | NET11-StateMachine |   989.78 ns |  1.00 |    1171 B |        1.00 |
|               |                    |             |       |           |             |
| Loop_Cached   | NET11-RuntimeAsync |   202.07 ns |  0.14 |         - |        0.00 |
| Loop_Cached   | NET11-StateMachine | 1,418.10 ns |  1.00 |      72 B |        1.00 |
|               |                    |             |       |           |             |
| Loop_NewTask  | NET11-RuntimeAsync |   203.02 ns |  0.05 |         - |        0.00 |
| Loop_NewTask  | NET11-StateMachine | 4,564.20 ns |  1.00 |   72072 B |        1.00 |

 
 */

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
