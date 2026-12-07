# Brimborium.akloisbissle

Brimborium.akloisbissle is a .NET proof of concept for composing asynchronous value-processing pipelines. It provides connection points for propagating values, errors, and completion, plus buffering and bulk-processing components.

## Getting started

Separate your pipeline into blocks that can be connected together. Each block can receive values, errors, and completion signals from upstream blocks and propagate them to downstream blocks.

Separater the dataflow from the services that provide the data. 
Use dependency injection to provide services to blocks.

## Error and completion handling

For buffer, bulk, and translate blocks, `ProcessError` forwards ordinary errors without completing the block by default. Set `ErrorAlsoDone` on a block's options to forward the error and then complete gracefully. An `AKBStopException` passed to `ProcessError` requests graceful completion regardless of that option; it is logged but not forwarded as an error. Completion drains admitted work and propagates downstream, not to upstream or sibling branches. New input is rejected once completion begins.

After `ProcessDone` starts completion on these blocks, cancelling its token cancels the caller's wait, not cleanup. Call `ProcessDone` again to await the same completion result.

## Build and test

```powershell
dotnet build

dotnet run --project .\test\Brimborium.Akloisbissle.Test\Brimborium.Akloisbissle.Test.csproj
```
