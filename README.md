# Brimborium.akloisbissle

Brimborium.akloisbissle is a .NET proof of concept for composing asynchronous value-processing pipelines. It provides connection points for propagating values, errors, and completion, plus buffering and bulk-processing components.

## Getting started

Separate your pipeline into blocks that can be connected together. Each block can receive values, errors, and completion signals from upstream blocks and propagate them to downstream blocks.

Separater the dataflow from the services that provide the data. 
Use dependency injection to provide services to blocks.

## Build and test

```powershell
dotnet build

dotnet run --project .\test\Brimborium.Akloisbissle.Test\Brimborium.Akloisbissle.Test.csproj
```
