namespace Brimborium.Akloisbissle.Blocks;

/// <summary>
/// Implements a base class for result sinks that can process values, errors, and completion signals, and manage connections to next parameter sources.
/// </summary>
/// <typeparam name="T"></typeparam>
[DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
public abstract class AKBBaseConnectionPoint<T> : IAKBConnectionPoint {
    protected readonly string Name;
    protected bool IsDone;

    /// <summary>
    /// Initializes a new instance of the AKBBaseResultSink class.
    /// </summary>
    /// <param name="name">The name of the result sink.</param>
    public AKBBaseConnectionPoint(string name) : base() {
        this.Name = name;
    }

    /// <inheritdoc/>
    public string GetName() => this.Name;

    public override string ToString() => this.Name;

    private string GetDebuggerDisplay() => this.Name;

    protected ImmutableList<AKBConnection<T>> ListNext = ImmutableList<AKBConnection<T>>.Empty;

    protected void AddNext(AKBConnection<T> item) {
        while (true) {
            var currentListNext = this.ListNext;
            var nextListNext = currentListNext.Add(item);
            var oldListNext = System.Threading.Interlocked.CompareExchange(ref this.ListNext, nextListNext, currentListNext);
            if (ReferenceEquals(currentListNext, oldListNext)) {
                return;
            }
        }
    }

    protected void RemoveNext(AKBConnection<T> item) {
        while (true) {
            var currentListNext = this.ListNext;
            var nextListNext = currentListNext.Remove(item);
            var oldListNext = System.Threading.Interlocked.CompareExchange(ref this.ListNext, nextListNext, currentListNext);
            if (ReferenceEquals(currentListNext, oldListNext)) {
                return;
            }
        }
    }

    protected void Disconnect(AKBConnection<T> item) {
        this.RemoveNext(item);
        item.NextParameterSource.OnDisconnected(item);
    }

    protected async Task WriteValue(T value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this.IsDone) {
            throw new AKBAlreadyDoneException();
        } else {
            await executionContext.LogProcessValue<T>(value, this).ConfigureAwait(false);

            var listNext = this.ListNext;
            foreach (var item in listNext) {
                await item.ProcessValue(value, executionContext, cancellation).ConfigureAwait(false);
            }
        }
    }

    protected async Task WriteError(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await executionContext.LogProcessError(error, this).ConfigureAwait(false);

        var listNext = this.ListNext;
        foreach (var item in listNext) {
            await item.ProcessError(error, executionContext, cancellation).ConfigureAwait(false);
        }
    }

    protected async Task WriteDone(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this.IsDone) {
            // already done
        } else {
            this.IsDone = true;

            await executionContext.LogProcessDone(force, this).ConfigureAwait(false);

            var listNext = this.ListNext;
            foreach (var item in listNext) {
                await item.ProcessDone(force, executionContext, cancellation).ConfigureAwait(false);
            }
        }
    }

    /// <summary>
    /// Registers the connection and notifies its parameter source that it is connected.
    /// </summary>
    /// <param name="connection">The connection to register.</param>
    /// <returns>A disposable that disconnects the connection when disposed.</returns>
    /// <example>
    /// <code>
    ///     public IDisposable ConnectTo(IAKBParameterSource<T> nextParameterSource)
    ///         => this.HandleConnectTo(new AKBConnection<T>(this, nextParameterSource));
    /// </code>
    /// </example>
    protected IDisposable HandleConnectTo(
        AKBConnection<T> connection
        ) {
        this.AddNext(connection);
        connection.NextParameterSource.OnConnected(connection);
        return ActionDisposable.Create(connection, this.Disconnect);
    }

    /// <summary>
    /// Determines whether the handle is connected.
    /// </summary>
    /// <returns><see langword="true"/> if at least one next handle exists; otherwise, <see langword="false"/>.</returns>
    protected bool HandleGetIsConnected() {
        return this.ListNext.Count > 0;
    }
}
