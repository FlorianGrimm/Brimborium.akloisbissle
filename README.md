# Brimborium.akloisbissle

Brimborium.akloisbissle is a .NET proof of concept for composing asynchronous value-processing pipelines. It provides connection points for propagating values, errors, and completion, plus buffering and bulk-processing components.

## Components

- `AKBValueSourceSink<T>`: sends values, errors, and completion to connected parameter sources.
- `AKBResultSink<T>`: forwards values, errors, and completion through a pipeline.
- `AKBResultSinkFirst<T>`: retains the first received value.
- `AKBResultSinkLast<T>`: retains the most recently received value.
- `AKBResultSinkList<T>`: collects all received values.
- `AKBBuffer<T>`: queues individual values for asynchronous processing.
- `AKBBulk<T>`: queues individual values and emits them as `List<T>` batches.
- `AKBExecutionContext`: carries logging and pipeline execution state.
- `AKBCollectionDisposable`: manages and disposes pipeline connections as a group.

## Basic pipeline

```csharp
using AKBCollectionDisposable collectionDisposable = new();
AKBLoggerToList logger = new();
AKBExecutionContext executionContext = new(logger);

AKBValueSourceSink<int> parameter = new(nameof(parameter));
AKBBuffer<int> buffer = new(nameof(buffer));
AKBResultSinkList<int> result = new(nameof(result));

parameter.ConnectTo(buffer, collectionDisposable);
buffer.ConnectTo(result, collectionDisposable);

await parameter.NextValue(1, executionContext, CancellationToken.None);
await parameter.NextDone(false, executionContext, CancellationToken.None);

if (result.TryGetValue(out List<int>? values))
{
    // values contains the processed values.
}
```

## Requirements

- .NET 11 SDK
- Microsoft.Extensions.DependencyInjection

## Build and test

```powershell
dotnet build
cd test\Brimborium.Akloisbissle.Test
dotnet run
```
