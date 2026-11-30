# Other changes in .NET 11 worth knowing

The big topics have runnable demos in `src/`: **unions**, **closed hierarchies**, **labeled break/continue**,
**extension indexers** and **runtime async**. Everything below is worth a mention, but not a demo.

Source: the official [What's new in .NET 11](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-11/overview)
pages. .NET 11 is an STS release with 24 months of support.

## C# 15

- **Collection expression arguments.** A `with(...)` element passes arguments to the collection's constructor, for example `[with(capacity: 10), .. items]` or `[with(StringComparer.OrdinalIgnoreCase), "a", "b"]`.
- **Non-virtual static interface members on older runtimes.** Static helper methods on interfaces now work even when the target runtime lacks default interface implementation support.
- **Memory safety (preview).** Needs `LangVersion=preview`. Pointer declarations, `&`, `fixed` and `stackalloc`-to-pointer no longer need `unsafe`; dereferencing still does. There is also a new `unsafe(expression)` form and a `safe` keyword. It's the start of a multi-release effort to redefine what "unsafe" means.

## Runtime

- **Higher minimum hardware.** x86/x64 now requires x86-64-v2 (ReadyToRun targets v3 on Windows and Linux). Windows Arm64 requires the LSE instruction set. Very old CPUs will refuse to start .NET 11.
- **Runtime async improvements.** Tiered compilation for async methods, Task/ValueTask factory intrinsics, continuations that skip ExecutionContext capture when nothing needs restoring, and smaller generated code.
- **JIT improvements.** Better bounds-check elimination, devirtualization and switch folding, plus Arm SVE2 and AVX-VNNI-512 intrinsics and hardware FP16 for `Half`.
- **CoreCLR on WebAssembly** now runs the libraries test suite end to end.
- **NativeAOT** dispatches interface calls faster through a shared helper.
- **Crash reports.** The runtime can log the managed stack trace and runtime state in-process before the app exits, including on mobile.

## Libraries

- **Zstandard** compression in `System.IO.Compression`, plus CRC32 validation when reading ZIP entries.
- **IEEE 754 decimal types:** `Decimal32`, `Decimal64`, `Decimal128`, and a generic `Complex<T>`.
- **LINQ:** `FullJoin`, and tuple-returning `Join`/`GroupJoin` overloads (also on `AsyncEnumerable`).
- **Process APIs:** run-and-capture helpers, `ProcessStartInfo.StartSuspended`, `Process.Signal(PosixSignal)`.
- **System.Text.Json:** union support (C# and F#), JSON Lines output, new naming and ignore controls.
- **Zero-copy streams:** `ReadOnlyMemoryStream`, `WritableMemoryStream`, `ReadOnlySequenceStream`, `StringStream`.
- **Async validation:** `AsyncValidationAttribute`, `IAsyncValidatableObject`, `Validator.ValidateObjectAsync`.
- **Networking:** a `DnsResolver` class with typed DNS records, HTTP request-body compression wrappers, configurable HTTP connection eviction.
- **Crypto:** experimental ML-KEM and HPKE, `X25519DiffieHellman`, incremental CBOR reading.
- **Smaller additions:** `EqualityComparer<T>.Create`, generic `Random.NextInteger<T>`, OpenTelemetry metrics for `MemoryCache`, `FORCE_COLOR` support in the console.

## SDK and CLI

- **NativeAOT CLI.** The `dotnet` CLI can serve commands from a NativeAOT entry point, skipping managed CLI startup. It and the MSBuild server are on by default.
- **File-based apps.** `#:include` splits a single-file app across files, DLL references can be included directly, and `dotnet format` supports these apps.
- **`dotnet run -e NAME=value`** passes environment variables from the command line.
- **`dotnet test`.** Live display of in-flight tests, Android/iOS/macOS test projects, xUnit v3 and NUnit templates, more run-level options.
- **`dotnet watch`.** Aspire integration, automatic crash recovery, device selection for MAUI.
- **Containers.** Multi-architecture images with Podman, reproducible image digests via `SOURCE_DATE_EPOCH`.
- **`--min-publish-age-hours`** on `dotnet nuget add source` sets a minimum age for packages.
- **Telemetry** uses OpenTelemetry instead of Application Insights.

## EF Core 11

- Complex types and JSON columns now work with TPT and TPC inheritance.
- Cleaner SQL: unneeded joins pruned, no-op casts removed; `FullJoin`, `MaxBy` and `MinBy` translate.
- SQL Server: `VECTOR_SEARCH()` and vector indexes, full-text search improvements, `JSON_CONTAINS`, JSON indexes.
- Cosmos DB: complex types, transactional batches, bulk execution, session token management.
- Migrations: `dotnet ef database update <name> --add` creates and applies a migration in one step.

## Not covered here

ASP.NET Core, Blazor, MAUI, Windows Forms and WPF each have their own "What's new" pages that I did not review for this repo.
