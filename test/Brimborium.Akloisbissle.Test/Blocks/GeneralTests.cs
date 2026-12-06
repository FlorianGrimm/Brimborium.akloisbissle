namespace Brimborium.Akloisbissle.Blocks;

public class GeneralTests {
    [Test]
    public async Task Test001() {
        ServiceProvider globalServiceProvider;
        {
            ServiceCollection serviceBuilder = new();
            serviceBuilder.AddBrimboriumAkloisbissle();
            serviceBuilder.AddBrimboriumAkloisbissleTest();
            serviceBuilder.AddLogging(loggingBuilder => {
                loggingBuilder.AddConsole();
            });
            globalServiceProvider = serviceBuilder.BuildServiceProvider();
        }
        var scopeServiceScope = globalServiceProvider.CreateScope();
        var scopeServiceProvider = scopeServiceScope.ServiceProvider;
        {
            CancellationToken cancellation = CancellationToken.None;
            var test001LogicService = scopeServiceProvider.GetRequiredService<Test3001LogicService>();
            Test3001Request request = new("Test");
            Test3001Response response = await test001LogicService.ExecuteAsync(request, cancellation).ConfigureAwait(false);
            await Assert.That(response.Content).IsEqualTo("Test0!,Test1!");
        }
        scopeServiceScope.Dispose();
        globalServiceProvider.Dispose();
    }
}

public sealed record Test3001Request(string Name);
public sealed record Test3001Response(string Content);


[Injectio.Attributes.RegisterScoped]
public class Test3001LogicService {
    public async Task<Test3001Response> ExecuteAsync(Test3001Request request, CancellationToken cancellation) {
        using (AKBCollectionDisposable collectionDisposable = new()) {
            AKBLoggerToList akbLogger = new();
            AKBExecutionContext executionContext = new([akbLogger]);
            AKBValue<string> parameter = new(name:nameof(parameter));
            AKBResultSinkList<string> resultSinkList = new(name:nameof(resultSinkList));
            Test3002DataBlock test3002DataBlock = new(name:nameof(test3002DataBlock));
            Test3003DataBlock test3003DataBlock = new(name:nameof(test3003DataBlock));
            collectionDisposable.ConnectTo(parameter, test3002DataBlock.Source1);
            collectionDisposable.ConnectTo(parameter, test3002DataBlock.Source2);
            collectionDisposable.ConnectTo(test3002DataBlock.Sink1, test3003DataBlock.Source);
            collectionDisposable.ConnectTo(test3002DataBlock.Sink2, test3003DataBlock.Source);
            collectionDisposable.ConnectTo(test3003DataBlock.Sink, resultSinkList);
            await parameter.NextValue(request.Name, executionContext, cancellation).ConfigureAwait(false);
            await parameter.NextDone(false, executionContext, cancellation).ConfigureAwait(false);

            await Assert.That(parameter.GetIsDone()).IsTrue();
            await Assert.That(test3002DataBlock.Source1.GetIsDone()).IsTrue();
            await Assert.That(test3002DataBlock.Source2.GetIsDone()).IsTrue();
            await Assert.That(test3002DataBlock.Sink1.GetResultSinkIsConnected()).IsTrue();
            await Assert.That(test3002DataBlock.Sink2.GetResultSinkIsConnected()).IsTrue();
            await Assert.That(test3003DataBlock.Source.GetIsDone()).IsTrue();
            await Assert.That(test3003DataBlock.Sink.GetResultSinkIsConnected()).IsTrue();
            await Assert.That(resultSinkList.GetIsDone()).IsTrue();

            var logItems = akbLogger.GetItems();
            await Assert.That(logItems).Count().IsGreaterThan(0);

            var actual = string.Join(";", logItems.Select(i => $"{i.Kind},{i.ConnectionPoint},{i.Value}"));
            await Assert.That(actual).IsEqualTo(
                "ProcessValue,parameter,Test;"+
                "ProcessValue,test3002DataBlock.Source1,Test;" +
                "ProcessValue,test3002DataBlock.Sink1,Test0;" +
                "ProcessValue,test3003DataBlock.Source,Test0;" +
                "ProcessValue,test3003DataBlock.Sink,Test0!;" +
                "ProcessValue,resultSinkList,Test0!;" +
                "ProcessValue,test3002DataBlock.Source2,Test;" +
                "ProcessValue,test3002DataBlock.Sink2,Test1;" +
                "ProcessValue,test3003DataBlock.Source,Test1;" +
                "ProcessValue,test3003DataBlock.Sink,Test1!;" +
                "ProcessValue,resultSinkList,Test1!;" +
                "ProcessDone,parameter,;" +
                "ProcessDone,test3002DataBlock.Source1,;" +
                "ProcessDone,test3002DataBlock.Sink1,;" +
                "ProcessDone,test3003DataBlock.Source,;" +
                "ProcessDone,test3003DataBlock.Sink,;" +
                "ProcessDone,resultSinkList,;" +
                "ProcessDone,test3002DataBlock.Source2,;" +
                "ProcessDone,test3002DataBlock.Sink2,"
                );

            if (resultSinkList.TryGetValue(out var listResult)) {
                return new Test3001Response(string.Join(",", listResult));
            }
        }
        return new Test3001Response("Failed");
    }
}

public class Test3002DataBlock : AKBConnectionPoint {
    public readonly AKBParameterSource<string> Source1;
    public readonly AKBParameterSource<string> Source2;
    public readonly AKBResultSink<string> Sink1;
    public readonly AKBResultSink<string> Sink2;

    public int Index;

    
    public Test3002DataBlock(string name):base(name) {
        this.Sink1 = new AKBResultSink<string>($"{name}.Sink1");
        this.Sink2 = new AKBResultSink<string>($"{name}.Sink2");
        this.Source1 = new AKBParameterSource<string>(
            onValue:this.HandleSource1ValueAsync, 
            onError:this.Sink1.NextError, 
            onDone:this.Sink1.NextDone, 
            name:$"{name}.Source1");
        this.Source2 = new AKBParameterSource<string>(
            onValue: this.HandleSource2ValueAsync,
            onError: this.Sink2.NextError,
            onDone: this.Sink2.NextDone,
            name: $"{name}.Source2");
    }

    public async Task HandleSource1ValueAsync(string value, AKBExecutionContext context, CancellationToken cancellation) {
        var index = this.Index++;
        await this.Sink1.NextValue($"{value}{index}", context, cancellation).ConfigureAwait(false);
    }

    public async Task HandleSource2ValueAsync(string value, AKBExecutionContext context, CancellationToken cancellation) {
        var index = this.Index++;
        await this.Sink2.NextValue($"{value}{index}", context, cancellation).ConfigureAwait(false);
    }

}

[Injectio.Attributes.RegisterScoped]
public class Test3003DataBlock {

    public readonly AKBParameterSource<string> Source;
    public readonly AKBResultSink<string> Sink;

    [Microsoft.Extensions.DependencyInjection.ActivatorUtilitiesConstructor]
    public Test3003DataBlock(string name) {
        this.Sink = new AKBResultSink<string>($"{name}.Sink");
        this.Source = new AKBParameterSource<string>(
            onValue: this.HandleValueAsync,
            onError: this.HandleErrorAsync,
            onDone: this.HandleDoneAsync,
            name: $"{name}.{nameof(this.Source)}");
    }

    private async Task HandleValueAsync(string value, AKBExecutionContext context, CancellationToken cancellation) {
        await Task.Delay(1, cancellation);
        var nextValue = $"{value}!";
        await this.Sink.NextValue(nextValue, context, cancellation).ConfigureAwait(false);
    }

    private Task HandleErrorAsync(Exception error, AKBExecutionContext context, CancellationToken cancellation)
        => this.Sink.NextError(error, context, cancellation);

    private async Task HandleDoneAsync(bool force, AKBExecutionContext context, CancellationToken cancellation) {
        await Task.Delay(10, cancellation);
        await this.Sink.NextDone(force, context, cancellation).ConfigureAwait(false);
        await Task.Delay(10, cancellation);
    }
}
