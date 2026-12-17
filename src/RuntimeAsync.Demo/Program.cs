using System.Diagnostics;
using System.Reflection;

// Runtime Async: the runtime, not the compiler, handles async suspend/resume.
// Same source code, same results -- but what you SEE on the stack, and what it costs, changes.

bool runtimeAsyncOn = IsRuntimeAsyncOn();
Console.WriteLine($"Runtime async compiled into this assembly: {(runtimeAsyncOn ? "ON" : "OFF")}");
Console.WriteLine($"Running on: {System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription}");
Console.WriteLine();

Console.WriteLine("=== 1. Live stack trace inside a chain of awaits ===");
await OuterAsync();

Console.WriteLine();
Console.WriteLine("=== 2. Behavior is identical: suspension, results and exceptions ===");
Console.WriteLine($"result = {await SumAsync(5)}");

try
{
    await ThrowAfterYieldAsync();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"caught: {ex.Message}");
    Console.WriteLine("exception stack trace (same shape with or without runtime async):");

    foreach (var line in ex.StackTrace!.Split('\n').Take(4)) 
        Console.WriteLine("  " + line.Trim());
}

static async Task OuterAsync()
{
    await Task.CompletedTask;
    await MiddleAsync();
}

static async Task MiddleAsync()
{
    await Task.CompletedTask;
    await InnerAsync();
}

static async Task InnerAsync()
{
    await Task.CompletedTask;
    var trace = new StackTrace(fNeedFileInfo: false);
    var frames = trace.GetFrames();
    Console.WriteLine($"frames captured inside InnerAsync: {frames.Length}");

    foreach (var frame in frames)
    {
        var m = frame.GetMethod();
        Console.WriteLine($"  at {m?.DeclaringType?.Name}.{m?.Name}");
    }

    Console.WriteLine("(With state machines you see AsyncMethodBuilderCore.Start / MoveNext frames; with runtime async you see the real call chain.)");
}

static async Task<int> SumAsync(int n)
{
    int total = 0;
    for (int i = 1; i <= n; i++)
    {
        await Task.Yield();
        total += i;
    }

    return total;
}

static async Task ThrowAfterYieldAsync()
{
    await Task.Yield();
    throw new InvalidOperationException("boom after a suspension");
}

static bool IsRuntimeAsyncOn()
{
    // Without runtime async the compiler tags every async method with [AsyncStateMachine(...)].
    // With runtime-async=on there is no state machine type, so the attribute is absent.
    var method = typeof(Program).Assembly.GetTypes()
        .SelectMany(t => t.GetMethods(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public))
        .First(m => m.Name.Contains("SumAsync"));
    
    bool hasAttribute = method.GetCustomAttribute<System.Runtime.CompilerServices.AsyncStateMachineAttribute>() is not null;
    return hasAttribute;
}
