using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Environments;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Running;
using BenchmarkDotNet.Toolchains.DotNetCli;
using RuntimeAsync.Benchmarks;

// Two short runs (about 2 minutes total). Both .NET 10 and .NET 11 runtimes must be installed.
//
//   dotnet run -c Release --framework net11.0 -- --filter "*"   -> .NET 11 with state machines vs runtime async
//   dotnet run -c Release --framework net10.0 -- --filter "*"   -> .NET 10 baseline (state machines)
//
// The host framework decides which jobs run, because the benchmark assembly itself is compiled
// once per framework (and runtime async is a compile-time switch).

// Short run: 1 process launch, few warmups, 10 measured iterations. Enough to see multi-x differences.
Job Quick() => Job.Default.WithLaunchCount(1).WithWarmupCount(3).WithIterationCount(10);

var config = DefaultConfig.Instance
    .WithOptions(ConfigOptions.DisableOptimizationsValidator); // generated jobs build Release; keep output readable

#if NET11_0_OR_GREATER
config = config
    .AddJob(Quick()
        .WithRuntime(CoreRuntime.Core11_0)
        .WithId("NET11-StateMachine")
        .AsBaseline())
    .AddJob(Quick()
        .WithRuntime(CoreRuntime.Core11_0)
        // Rebuilds the benchmark assembly with <Features>runtime-async=on</Features> (see the csproj).
        .WithArguments([new MsBuildArgument("/p:UseRuntimeAsyncBench=true")])
        .WithId("NET11-RuntimeAsync"));
#else
config = config
    .AddJob(Quick()
        .WithRuntime(CoreRuntime.Core10_0)
        .WithId("NET10-StateMachine"));
#endif

BenchmarkRunner.Run<AsyncBenchmarks>(config, args);
