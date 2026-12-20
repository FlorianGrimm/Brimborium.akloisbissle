
namespace Brimborium.Akloisbissle.Fluss;

public class AKBConnectionPoint<TValue>
    : IAKBProcess<TValue> {
    public AKBConnectionPoint() {
    }


    public bool HasSourceConnection() {
        while (this.FirstSourceConnection is { } currentConnection) {
            if (currentConnection.IsDone) {
                this.FirstSourceConnection = currentConnection.NextSourceConnection;
                continue;
            } else {
                return true;
            }
        }
        return false;
    }

    public bool HasTargetConnection() {
        while (this.FirstTargetConnection is { } currentConnection) {
            if (currentConnection.IsDone) {
                this.FirstTargetConnection = currentConnection.NextTargetConnection;
                continue;
            } else {
                return true;
            }
        }
        return false;
    }

    public virtual async Task NextValueAsync(TValue value, CancellationToken cancellation) {
        AKBConnection<TValue>? previousConnection = default;
        while (this.FirstTargetConnection is { } currentConnection) {
            if (currentConnection.IsDone) {
                this.FirstTargetConnection = currentConnection.NextTargetConnection;
                continue;
            } else {
                await currentConnection.NextValueAsync(value, cancellation).ConfigureAwait(false);
                previousConnection = currentConnection;
                break;
            }
        }
        while (previousConnection is { }
            && previousConnection.NextTargetConnection is { } currentConnection) {
            if (currentConnection.IsDone) {
                previousConnection.NextTargetConnection = currentConnection.NextTargetConnection;
            } else {
                await currentConnection.NextValueAsync(value, cancellation).ConfigureAwait(false);
                previousConnection = currentConnection;
            }
        }
    }

    public virtual async Task NextErrorAsync(Exception error, CancellationToken cancellation) {
        AKBConnection<TValue>? previousConnection = default;
        while (this.FirstTargetConnection is { } currentConnection) {
            if (currentConnection.IsDone) {
                this.FirstTargetConnection = currentConnection.NextTargetConnection;
                continue;
            } else {
                await currentConnection.NextErrorAsync(error, cancellation).ConfigureAwait(false);
                previousConnection = currentConnection;
                break;
            }
        }
        while (previousConnection is { }
            && previousConnection.NextTargetConnection is { } currentConnection) {
            if (currentConnection.IsDone) {
                previousConnection.NextTargetConnection = currentConnection.NextTargetConnection;
            } else {
                await currentConnection.NextErrorAsync(error, cancellation).ConfigureAwait(false);
                previousConnection = currentConnection;
            }
        }
    }

    public virtual async Task NextDoneAsync(bool force, CancellationToken cancellation) {
        await this.HandleNextDoneAsync(force, cancellation).ConfigureAwait(false);
        AKBConnection<TValue>? previousConnection = default;
        while (this.FirstTargetConnection is { } currentConnection) {
            if (currentConnection.IsDone) {
                this.FirstTargetConnection = currentConnection.NextTargetConnection;
                continue;
            } else {
                await currentConnection.NextDoneAsync(force, cancellation).ConfigureAwait(false);
                previousConnection = currentConnection;
                break;
            }
        }
        while (previousConnection is { }
            && previousConnection.NextTargetConnection is { } currentConnection) {
            if (currentConnection.IsDone) {
                previousConnection.NextTargetConnection = currentConnection.NextTargetConnection;
            } else {
                await currentConnection.NextDoneAsync(force, cancellation).ConfigureAwait(false);
                previousConnection = currentConnection;
            }
        }
    }

    public virtual async Task HandleNextDoneAsync(bool force, CancellationToken cancellation) {
    }


    protected AKBConnection<TValue>? FirstSourceConnection;
    protected AKBConnection<TValue>? FirstTargetConnection;

    public virtual AKBConnection<TValue> Connect(AKBConnectionPoint<TValue> target) {
        AKBConnection<TValue> result = new(this, target);
        setTargetConnection(this, result);
        setSourceConnection(target, result);
        return result;

        static void setTargetConnection(AKBConnectionPoint<TValue> source, AKBConnection<TValue> result) {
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

        static void setSourceConnection(AKBConnectionPoint<TValue> target, AKBConnection<TValue> result) {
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
}
public class AKBConnection<TValue>
    : IAKBProcess<TValue> {
    public readonly AKBConnectionPoint<TValue> Source;
    public readonly AKBConnectionPoint<TValue> Target;
    public bool IsDone;

    public AKBConnection(AKBConnectionPoint<TValue> source, AKBConnectionPoint<TValue> target) {
        this.Source = source;
        this.Target = target;
    }

    internal protected AKBConnection<TValue>? NextSourceConnection;
    internal protected AKBConnection<TValue>? NextTargetConnection;

    public virtual async Task NextValueAsync(TValue value, CancellationToken cancellation) {
        if (this.IsDone) {
            // skip
        } else {
            await this.Target.NextValueAsync(value, cancellation).ConfigureAwait(false);
        }
        //if (this.NextTargetConnection is { } connection) {
        //    await connection.NextValueAsync(value, cancellation).ConfigureAwait(false);
        //}
    }

    public virtual async Task NextErrorAsync(Exception error, CancellationToken cancellation) {
        if (this.NextTargetConnection is { } connection) {
            await connection.NextErrorAsync(error, cancellation).ConfigureAwait(false);
        }
    }

    public virtual async Task NextDoneAsync(bool force, CancellationToken cancellation) {
        if (this.IsDone) {
            // skip
        } else {
            this.IsDone = true;
            await this.Target.NextDoneAsync(force, cancellation).ConfigureAwait(false);
        }
        if (this.NextTargetConnection is { } connection) {
            await connection.NextDoneAsync(force, cancellation).ConfigureAwait(false);
        }
    }
}
