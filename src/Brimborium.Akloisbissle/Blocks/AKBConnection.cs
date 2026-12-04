namespace Brimborium.Akloisbissle.Blocks;

/// <summary>
/// Connects a result sink to the next parameter source and tracks the connection's lifecycle and position in a
/// connection chain.
/// </summary>
/// <remarks>A connection can be marked done or disconnected and linked to another connection.</remarks>
/// <typeparam name="T">The type of values processed by the connection.</typeparam>
/// <param name="resultSink">The sink that receives results associated with the connection.</param>
/// <param name="nextParameterSource">The source that processes values, errors, and completion notifications for the connection.</param>
public sealed class AKBConnection<T>(
        IAKBResultSink<T> resultSink,
        IAKBParameterSource<T> nextParameterSource
    ) : IAKBParameterSourceProcess<T> {
    private readonly System.Threading.Lock _Lock = new();
    private readonly IAKBResultSink<T> _ResultSink = resultSink;
    private readonly IAKBParameterSource<T> _NextParameterSource = nextParameterSource;
    private bool _IsDone;

    /// <inheritdoc/>
    public string GetName() => $"Connection<{this._ResultSink.GetName()}->{this._NextParameterSource.GetName()}>";

    /// <summary>
    /// Gets the result sink.
    /// </summary>
    public IAKBResultSink<T> ResultSink => this._ResultSink;

    /// <summary>
    /// Gets the next parameter source.
    /// </summary>
    public IAKBParameterSource<T> NextParameterSource => this._NextParameterSource;

    // a single list of AKBConnection<T> with the same NextParameterSource.
    private AKBConnection<T>? _NextConnection;

    /// <summary>
    /// Gets the next connected connection.
    /// </summary>
    /// <returns>The next connection, or <c>null</c> if none is available.</returns>
    public AKBConnection<T>? GetNextConnection() {
        if ((this._NextConnection is { } nextConnection)
            && (nextConnection.GetIsDisconnected())) {
            this._NextConnection = nextConnection.GetNextConnection();
        }
        return this._NextConnection;
    }

    private bool _IsDisconnected;

    /// <summary>
    /// Marks the connection as disconnected.
    /// </summary>
    /// <returns><see langword="true"/> if the connection was marked disconnected; otherwise, <see langword="false"/>.</returns>
    public bool SetIsDisconnected() {
        if (this._IsDisconnected) {
            return false;
        } else {
            this._IsDisconnected = true;
            return true;
        }
    }
    public bool GetIsDisconnected() => this._IsDisconnected;

    public bool GetIsDone() => this._IsDone;

    public async Task ProcessValue(T value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._IsDone) {
            throw new AKBAlreadyDoneException();
        } else if (this._IsDisconnected) {
            throw new AKBAlreadyDisconnectedException();
        } else {
            await this._NextParameterSource.ProcessValue(value, executionContext, cancellation);
        }
    }

    public async Task ProcessError(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this._NextParameterSource.ProcessError(error, executionContext, cancellation);
    }

    public async Task ProcessDone(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._IsDone) {
            // already done
        } else {
            this._IsDone = true;
            await this._NextParameterSource.ProcessDone(force, executionContext, cancellation);
        }
    }

    /// <summary>
    /// Sets the new connection as the current connection, linking it to the previous connection when one exists.
    /// </summary>
    /// <param name="thisConnection">A reference to the current connection; may be null.</param>
    /// <param name="newConnection">The connection to set as current.</param>
    public static void HandleOnConnected(ref AKBConnection<T>? thisConnection, AKBConnection<T> newConnection) {
        while (thisConnection is { } thatConnection) {
            using (thatConnection._Lock.EnterScope()) {
                if (thisConnection is { } currentConnection) {
                    if (ReferenceEquals(thatConnection, currentConnection)) {
                        newConnection._NextConnection = currentConnection;
                        thisConnection = newConnection;
                        return;
                    }
                }
            }
        } 
        
        {
            thisConnection = newConnection;
        }
    }

    /// <summary>
    /// Marks the old connection as disconnected and advances the connection reference past completed or disconnected
    /// connections.
    /// </summary>
    /// <param name="thisConnection">The connection reference to advance past completed or disconnected connections.</param>
    /// <param name="oldconnection">The connection to mark as disconnected.</param>
    public static void HandleOnDisconnected(ref AKBConnection<T>? thisConnection, AKBConnection<T> oldconnection) {
        if (oldconnection.SetIsDisconnected()) {
            //
        } else {
            return;
        }

        while (thisConnection is { } thatConnection) {
            using (thatConnection._Lock.EnterScope()) {
                if (thisConnection is { } currentConnection) {
                    if (ReferenceEquals(thatConnection, currentConnection)) {
                        if (currentConnection._IsDisconnected) {
                            thisConnection = currentConnection._NextConnection;
                        } else {
                            return;
                        }
                    }
                }
            }
        }
    }

    /// <summary>
    /// Determines whether the connection chain contains an active connection.
    /// </summary>
    /// <param name="thisConnection">The connection to check; advanced past completed or disconnected connections to the first active connection, or
    /// set to null if none remains.</param>
    /// <returns>true if an active connection is found; otherwise, false.</returns>
    public static bool GetIsConnected(ref AKBConnection<T>? thisConnection) {
        while (thisConnection is { } thatConnection) {
            using (thatConnection._Lock.EnterScope()) {
                if (thisConnection is { } currentConnection) {
                    if (ReferenceEquals(thatConnection, currentConnection)) {
                        if (currentConnection._IsDisconnected) {
                            thisConnection = currentConnection._NextConnection;
                        } else {
                            return true;
                        }
                    }
                }
            }
        }

        return false;
    }
}
