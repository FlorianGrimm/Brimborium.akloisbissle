namespace Brimborium.Akloisbissle.Fluss;

public sealed class AKBBlockParameter<TValue> {
    public string Name { get; }
    public AKBBlockLogger BlockLogger { get; }
    public AKBSinkOptions Options { get; }

    public AKBBlockParameter(
        string name,
        AKBBlockLogger blockLogger,
        AKBSinkOptions options
        ) {
        this.Name = name;
        this.BlockLogger = blockLogger;
        this.Options = options;
    }

    public AKBConnection<TValue> Connect(AKBBlockResult<TValue> source) {
        throw new NotImplementedException();
    }

    public Task NextValueAsync(TValue value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        throw new NotImplementedException();
    }

    public Task NextErrorAsync(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        throw new NotImplementedException();
    }

    public Task NextDoneAsync(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
        throw new NotImplementedException();
    }
    /*
protected ImmutableList<IAKBConnectionSource<TValue>> _ListConnectionThisSourceToNextSink = ImmutableList<IAKBConnectionSource<TValue>>.Empty;
protected ImmutableList<IAKBConnectionSink<TValue>> _ListConnectionThisSinkFromPrevSource = ImmutableList<IAKBConnectionSink<TValue>>.Empty;

public IAKBConnection<TValue, TOut> Connect<TOut>(
   IAKBConnectionSink<TOut> nextConnectionPoint, 
   IAKBTransformation<TValue, TOut> transformation
   ) {
   //AKBConnection<TValue, TOut> result = new(
   //    this,
   //    nextConnectionPoint, 
   //    transformation
   //    );
   //this._ListConnectionThisSourceToNextSink=this._ListConnectionThisSourceToNextSink.Add(result);
   //nextConnectionPoint.OnConnectedFrom(result);
   //return result;
   throw new NotImplementedException();
}

public void OnConnectedFrom(IAKBConnectionSink<TValue> connection) {
   this._ListConnectionThisSinkFromPrevSource=this._ListConnectionThisSinkFromPrevSource.Add(connection);
}

public async Task NextValueAsync(TValue value, AKBExecutionContext executionContext, CancellationToken cancellation) {
   //var list = this._ListConnectionThisSourceToNextSink;
   //foreach(var connectionSink in list) {
   //    await connectionSink.NextValueAsync(value, executionContext, cancellation).ConfigureAwait(false);
   //}
   await Task.CompletedTask;
}

public async Task NextErrorAsync(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
   //var list = this._ListConnectionThisSourceToNextSink;
   //foreach (var connection in list) {
   //    await connection.NextErrorAsync(error, executionContext, cancellation).ConfigureAwait(false);
   //}
   await Task.CompletedTask;
}

public async Task NextDoneAsync(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
   //var list = this._ListConnectionThisSourceToNextSink;
   //foreach (var connection in list) {
   //    await connection.NextDoneAsync(force, executionContext, cancellation).ConfigureAwait(false);
   //}
   await Task.CompletedTask;
}

public ValueTask DisconnectAsync(IAKBConnection connection) {
   //if (connection is IAKBConnectionSource<TOut> connectionSource) {
   //    await connection.DisconnectAsync(this).ConfigureAwait(false);
   //}
   return ValueTask.CompletedTask;
}

public ValueTask DisconnectAsync(IAKBConnectionSource<TValue> connection) {
   throw new NotImplementedException();
}

public ValueTask OnDisconnectedFromAsync(IAKBConnection connection) {
   return ValueTask.CompletedTask;
}

public ValueTask OnDisconnectedFromAsync(IAKBConnectionSink<TValue> connection) {
   throw new NotImplementedException();
}
*/
}
