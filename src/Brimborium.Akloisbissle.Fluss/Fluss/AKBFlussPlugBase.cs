namespace Brimborium.Akloisbissle.Fluss;

public abstract class AKBFlussPlugBase {
    protected AKBFlussPlugBase(
        string name,
        AKBBlockLogger blockLogger
        ) {
        this.Name = name;
        this.BlockLogger = blockLogger;
    }

    public readonly string Name;

    protected bool _IsDone;

    protected bool IsDisposed;

    public bool IsDone => this._IsDone;

    protected readonly AKBBlockLogger BlockLogger;

    internal protected AKBConnectionBase? FirstSourceConnection;

    internal protected AKBConnectionBase? FirstTargetConnection;

}

public static class AKBFlussPlugBaseExtension {
    public static void HandleConnect(AKBFlussPlugBase source, AKBFlussPlugBase target, AKBConnectionBase result) {
        {
            setTargetConnection(source, result);
            setSourceConnection(target, result);
        }

        static void setTargetConnection(AKBFlussPlugBase source, AKBConnectionBase result) {
            while (true) {
                var currentTargetConnection = source.FirstTargetConnection;
                result.NextTargetConnection = currentTargetConnection;
                var oldTargetConnection = System.Threading.Interlocked.CompareExchange(
                    ref source.FirstTargetConnection, result, currentTargetConnection);
                if (ReferenceEquals(oldTargetConnection, currentTargetConnection)) {
                    return;
                }
            }
        }

        static void setSourceConnection(AKBFlussPlugBase target, AKBConnectionBase result) {
            while (true) {
                var currentSourceConnection = target.FirstSourceConnection;
                result.NextSourceConnection = currentSourceConnection;
                var oldSourceConnection = System.Threading.Interlocked.CompareExchange(
                    ref target.FirstSourceConnection, result, currentSourceConnection);
                if (ReferenceEquals(oldSourceConnection, currentSourceConnection)) {
                    return;
                }
            }
        }
    }

    extension(AKBFlussPlugBase plugBase) {

        public bool HasSourceConnection() {
            while (plugBase.FirstSourceConnection is { } currentConnection) {
                if (currentConnection.GetIsDone()) {
                    plugBase.FirstSourceConnection = currentConnection.NextSourceConnection;
                    continue;
                } else {
                    return true;
                }
            }
            return false;
        }

        public bool HasTargetConnection() {
            while (plugBase.FirstTargetConnection is { } currentConnection) {
                if (currentConnection.GetIsDone()) {
                    plugBase.FirstTargetConnection = currentConnection.NextTargetConnection;
                    continue;
                } else {
                    return true;
                }
            }
            return false;
        }

        public async Task SendNextValueAsync<TOut>(TOut value, AKBExecutionContext executionContext, CancellationToken cancellation) {
            AKBConnection<TOut>? previousConnection = default;
            while (plugBase.FirstTargetConnection is { } currentConnection) {
                if (currentConnection.GetIsDone()) {
                    plugBase.FirstTargetConnection = currentConnection.NextTargetConnection;
                    continue;
                } else if (currentConnection is AKBConnection<TOut> currentConnectionOut) {
                    await currentConnectionOut.OnNextValueAsync(value, executionContext, cancellation).ConfigureAwait(false);
                    previousConnection = currentConnectionOut;
                    break;
                } else {
                    throw new Exception();
                }
            }
            while (previousConnection is { }
                && previousConnection.NextTargetConnection is { } currentConnection) {
                if (currentConnection.GetIsDone()) {
                    previousConnection.NextTargetConnection = currentConnection.NextTargetConnection;
                } else if (currentConnection is AKBConnection<TOut> currentConnectionOut) {
                    await currentConnectionOut.OnNextValueAsync(value, executionContext, cancellation).ConfigureAwait(false);
                    previousConnection = currentConnectionOut;
                } else {
                    throw new Exception();
                }
            }
        }

        public async Task SendNextErrorAsync<TOut>(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
            AKBConnection<TOut>? previousConnection = default;
            while (plugBase.FirstTargetConnection is { } currentConnection) {
                if (currentConnection.GetIsDone()) {
                    plugBase.FirstTargetConnection = currentConnection.NextTargetConnection;
                    continue;
                } else if (currentConnection is AKBConnection<TOut> currentConnectionOut) {
                    await currentConnectionOut.OnNextErrorAsync(error, executionContext, cancellation).ConfigureAwait(false);
                    previousConnection = currentConnectionOut;
                    break;
                } else {
                    throw new Exception();
                }
            }
            while (previousConnection is { }
                && previousConnection.NextTargetConnection is { } currentConnection) {
                if (currentConnection.GetIsDone()) {
                    previousConnection.NextTargetConnection = currentConnection.NextTargetConnection;
                } else if (currentConnection is AKBConnection<TOut> currentConnectionOut) {
                    await currentConnectionOut.OnNextErrorAsync(error, executionContext, cancellation).ConfigureAwait(false);
                    previousConnection = currentConnectionOut;
                } else {
                    throw new Exception();
                }
            }
        }

        public async Task SendNextDoneAsync<TOut>(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
            AKBConnection<TOut>? previousConnection = default;
            while (plugBase.FirstTargetConnection is { } currentConnection) {
                if (currentConnection.GetIsDone()) {
                    plugBase.FirstTargetConnection = currentConnection.NextTargetConnection;
                    continue;
                } else if (currentConnection is AKBConnection<TOut> currentConnectionOut) {
                    await currentConnectionOut.OnNextDoneAsync(force, executionContext, cancellation).ConfigureAwait(false);
                    previousConnection = currentConnectionOut;
                    break;
                } else {
                    throw new Exception();
                }
            }
            while (previousConnection is { }
                && previousConnection.NextTargetConnection is { } currentConnection) {
                if (currentConnection.GetIsDone()) {
                    previousConnection.NextTargetConnection = currentConnection.NextTargetConnection;
                } else if (currentConnection is AKBConnection<TOut> currentConnectionOut) {
                    await currentConnectionOut.OnNextDoneAsync(force, executionContext, cancellation).ConfigureAwait(false);
                    previousConnection = currentConnectionOut;
                } else {
                    throw new Exception();
                }
            }
        }

    }
}

public abstract class AKBFlussPlugProcessReceiver<TIn>
    : AKBFlussPlugBase
    , IAKBProcessReceiver<TIn>
    , IDisposable {
    protected AKBFlussPlugProcessReceiver(
        string name,
        AKBBlockLogger blockLogger,
        AKBFlussPlugOptions options
        ) : base(name, blockLogger) {
        this.OnErrorSetDone = options.OnErrorSetDone;
        this.MaxDegreeOfParallelism = new AKBMaxDegreeOfParallelism(options.MaxDegreeOfParallelism);
    }

    protected readonly bool OnErrorSetDone;
    protected AKBMaxDegreeOfParallelism MaxDegreeOfParallelism;

    public void Dispose() {
        AKBMaxDegreeOfParallelism.Dispose(ref this.MaxDegreeOfParallelism);
    }

    public virtual async Task OnNextValueAsync(TIn value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._IsDone) { throw new AKBAlreadyDoneException(); }

        using (await this.MaxDegreeOfParallelism.WaitValueAsync(cancellation).ConfigureAwait(false)) {
            try {
                await this.HandleOnNextValueAsync(value, executionContext, cancellation).ConfigureAwait(false);
            } catch (System.Exception error) {
                this.BlockLogger.LogError(error, this.Name, string.Empty);
                await this.HandleOnNextErrorAsync(error, executionContext, cancellation).ConfigureAwait(false);
            }
        }
    }

    public virtual async Task OnNextErrorAsync(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (error is AKBDoneException) {
            await this.OnNextDoneAsync(false, executionContext, cancellation).ConfigureAwait(false);
            return;
        }
        using (await this.MaxDegreeOfParallelism.WaitValueAsync(cancellation).ConfigureAwait(false)) {
            await this.HandleOnNextErrorAsync(error, executionContext, cancellation).ConfigureAwait(false);
        }
        if (this.OnErrorSetDone) {
            await this.OnNextDoneAsync(false, executionContext, cancellation).ConfigureAwait(false);
        }
    }

    public virtual async Task OnNextDoneAsync(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._IsDone) {
            return;
        }
        bool hasSetDone = false;
        try {
            using (await this.MaxDegreeOfParallelism.WaitConnectOrDoneAsync(cancellation).ConfigureAwait(false)) {
                if (this._IsDone) {
                    return;
                }
                bool hasSourceConnection = this.HasSourceConnection();
                if (hasSourceConnection) {
                    return;
                }
                hasSetDone = this._IsDone = true;
                using (await this.MaxDegreeOfParallelism.WaitAllValueAsync(cancellation).ConfigureAwait(false)) {
                    await this.HandleOnNextDoneAsync(force, executionContext, cancellation).ConfigureAwait(false);
                }
            }
        } finally {
            if (hasSetDone) {
                AKBMaxDegreeOfParallelism.Dispose(ref this.MaxDegreeOfParallelism);
            }
        }
    }

    public abstract Task HandleOnNextValueAsync(TIn value, AKBExecutionContext executionContext, CancellationToken cancellation);
    public abstract Task HandleOnNextErrorAsync(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation);
    public abstract Task HandleOnNextDoneAsync(bool force, AKBExecutionContext executionContext, CancellationToken cancellation);


    /// <summary>
    /// Connects this plug to the specified target plug.
    /// Use this if the caller is not the constructor.
    /// </summary>
    /// <param name="target">The target plug to connect.</param>
    /// <param name="cancellation">stop sign</param>
    /// <returns>A connection to the target plug.</returns>
    public async Task<AKBConnection<TIn>> ConnectAsync(AKBFlussPlugProcessReceiver<TIn> target, CancellationToken cancellation) {
        using (await this.MaxDegreeOfParallelism.WaitConnectOrDoneAsync(cancellation).ConfigureAwait(false)) {
            return this.Connect(target);
        }
    }

    /// <summary>
    /// Connects this plug to the specified target plug.
    /// Use this within the constructor.
    /// </summary>
    /// <param name="target">The target plug to connect.</param>
    /// <returns>A connection to the target plug.</returns>
    public virtual AKBConnection<TIn> Connect(AKBFlussPlugProcessReceiver<TIn> target) {
        if (this.GetIsDone()) { throw new AKBAlreadyDoneException(); }

        AKBConnection<TIn> result = new(this, target);
        AKBFlussPlugBaseExtension.HandleConnect(this, target, result);
        return result;
    }
}

public abstract class AKBFlussPlugProcess<TOut>
    : AKBFlussPlugBase
    , IAKBProcess<TOut>
    , IDisposable {
    protected AKBFlussPlugProcess(
        string name,
        AKBBlockLogger blockLogger,
        AKBFlussPlugOptions options
        ) : base(name, blockLogger) {
        this.OnErrorSetDone = options.OnErrorSetDone;
        this.MaxDegreeOfParallelism = new AKBMaxDegreeOfParallelism(options.MaxDegreeOfParallelism);
    }

    protected readonly bool OnErrorSetDone;
    protected AKBMaxDegreeOfParallelism MaxDegreeOfParallelism;

    public void Dispose() {
        AKBMaxDegreeOfParallelism.Dispose(ref this.MaxDegreeOfParallelism);
    }

    public virtual async Task NextValueAsync(TOut value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        try {
            await this.HandleNextValueAsync(value, executionContext, cancellation).ConfigureAwait(false);
        } catch (System.Exception error) {
            this.BlockLogger.LogError(error, this.Name, string.Empty);
            await this.HandleNextErrorAsync(error, executionContext, cancellation).ConfigureAwait(false);
        }
    }

    public virtual async Task HandleNextValueAsync(TOut value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this.SendNextValueAsync<TOut>(value, executionContext, cancellation).ConfigureAwait(false);
    }

    public virtual async Task NextErrorAsync(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (error is AKBDoneException) {
            await this.ProcessDoneAsync(executionContext, cancellation).ConfigureAwait(false);
            return;
        }

        await this.HandleNextErrorAsync(error, executionContext, cancellation).ConfigureAwait(false);
    }

    public virtual async Task HandleNextErrorAsync(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this.SendNextErrorAsync<TOut>(error, executionContext, cancellation).ConfigureAwait(false);
    }


    public virtual async Task NextDoneAsync(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._IsDone) {
            return;
        }
        bool hasSetDone = false;
        try {
            using (await this.MaxDegreeOfParallelism.WaitConnectOrDoneAsync(cancellation).ConfigureAwait(false)) {
                if (this._IsDone) {
                    return;
                }
                bool hasSourceConnection = this.HasSourceConnection();
                if (hasSourceConnection) {
                    return;
                }
                hasSetDone = this._IsDone = true;
                using (await this.MaxDegreeOfParallelism.WaitAllValueAsync(cancellation).ConfigureAwait(false)) {
                    await this.HandleNextDoneAsync(force, executionContext, cancellation).ConfigureAwait(false);
                }
            }
        } finally {
            if (hasSetDone) {
                AKBMaxDegreeOfParallelism.Dispose(ref this.MaxDegreeOfParallelism);
            }
        }
    }

    public virtual async Task HandleNextDoneAsync(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this.SendNextDoneAsync<TOut>(force, executionContext, cancellation).ConfigureAwait(false);
    }

}

public abstract class AKBFlussPlugBase<TIn, TOut>
    : AKBFlussPlugProcessReceiver<TIn>
    , IAKBProcess<TOut> {
    protected AKBFlussPlugBase(
        string name,
        AKBBlockLogger blockLogger,
        AKBFlussPlugOptions options
        ) : base(name, blockLogger, options) {
    }


    public async Task NextValueAsync(TOut value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this.SendNextValueAsync<TOut>(value, executionContext, cancellation).ConfigureAwait(false);
    }

    public async Task NextErrorAsync(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this.SendNextErrorAsync<TOut>(error, executionContext, cancellation).ConfigureAwait(false);
    }

    public virtual async Task NextDoneAsync(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this.SendNextDoneAsync<TOut>(force, executionContext, cancellation).ConfigureAwait(false);
    }
}

public record class AKBFlussPlugOptions(
    bool OnErrorSetDone,
    int MaxDegreeOfParallelism
) {

    public static AKBFlussPlugOptions Zero { get { return Nested.Zero; } }
    public static AKBFlussPlugOptions One { get { return Nested.One; } }
    public static AKBFlussPlugOptions Cpu { get { return Nested.Cpu; } }

    private class Nested {
        // Explicit static constructor to tell C# compiler
        // not to mark type as beforefieldinit
        static Nested() { }

        internal static readonly AKBFlussPlugOptions Zero = new AKBFlussPlugOptions(
            OnErrorSetDone: false,
            MaxDegreeOfParallelism: 0);

        internal static readonly AKBFlussPlugOptions One = new AKBFlussPlugOptions(
            OnErrorSetDone: false,
            MaxDegreeOfParallelism: 1);

        internal static readonly AKBFlussPlugOptions Cpu = new AKBFlussPlugOptions(
            OnErrorSetDone: false,
            MaxDegreeOfParallelism: System.Environment.ProcessorCount);
    }

    public AKBFlussPlugOptions EnsureMinimumMaxDOP(
        int minimumMaxDegreeOfParallelism
        ) {
        if (this.MaxDegreeOfParallelism < minimumMaxDegreeOfParallelism) {
            return this with { MaxDegreeOfParallelism = minimumMaxDegreeOfParallelism };
        } else {
            return this;
        }
    }
}

//