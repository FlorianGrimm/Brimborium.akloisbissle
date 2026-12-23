namespace Brimborium.Akloisbissle.Fluss;


public class AKBFlussProcess
    : IAKBFlussProcess {
    protected bool IsDone;
    public AKBFlussProcess(
        string name
        ) {
        this.Name = name;
    }
    public string Name { get; }

    public bool GetIsDone() => this.IsDone;

}

public class AKBFlussProcess<TValue>
    : AKBFlussProcess
    , IAKBFlussProcess<TValue> {
    public AKBFlussProcess(
        string name
        ) : base(name) {
    }

    public virtual Task NextValueAsync(TValue value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        throw new NotImplementedException();
    }

    public virtual Task NextErrorAsync(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        throw new NotImplementedException();
    }

    public virtual Task NextDoneAsync(AKBExecutionContext executionContext, CancellationToken cancellation) {
        throw new NotImplementedException();
    }

    public virtual Task NextFinishAsync(CancellationToken cancellation) {
        throw new NotImplementedException();
    }

}


public sealed class AKBFlussPlug<TValue>
    : AKBFlussProcess
    , IAKBFlussProcess<TValue>
    , IAKBFlussProcessSource<TValue> {
    private readonly System.Threading.Lock _Lock = new();
    private AKBFlussProcessSource<TValue>? _ProcessSource;

    public AKBFlussPlug(
        string name
        ) : base(name) {
    }

    public  Task NextValueAsync(TValue value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        throw new NotImplementedException();
    }

    public  Task NextErrorAsync(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        throw new NotImplementedException();
    }

    public  Task NextDoneAsync(AKBExecutionContext executionContext, CancellationToken cancellation) {
        throw new NotImplementedException();
    }

    public  Task NextFinishAsync(CancellationToken cancellation) {
        throw new NotImplementedException();
    }

    public IAKBFlussConnection<TValue> Connect(IAKBFlussProcess<TValue> next) {
        var processSource = (this._ProcessSource ??= new());
        return processSource.Connect(next);
    }

}


public class AKBFlussProcessSource<TValue>
    : IAKBFlussProcessSource<TValue>
    , IAKBFlussProcess<TValue> {
    protected readonly System.Threading.Lock Lock = new();
    protected ImmutableArray<IAKBFlussConnection<TValue>> ListTarget;
    public AKBFlussProcessSource() {
        this.ListTarget = ImmutableArray<IAKBFlussConnection<TValue>>.Empty;
    }

    public async Task NextValueAsync(TValue value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        var listTarget = this.ListTarget;
        foreach (var target in listTarget) {
            if (target is IAKBFlussProcess process) {
                if (process.GetIsDone()) {
                    using (this.Lock.EnterScope()) {
                        this.ListTarget = this.ListTarget.Remove(target);
                        continue;
                    }
                }
            }
            await target.NextValueAsync(value, executionContext, cancellation).ConfigureAwait(false);
        }
    }

    public async Task NextErrorAsync(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        var listTarget = this.ListTarget;
        foreach (var target in listTarget) {
            if (target is IAKBFlussProcess process) {
                if (process.GetIsDone()) {
                    using (this.Lock.EnterScope()) {
                        this.ListTarget = this.ListTarget.Remove(target);
                        continue;
                    }
                }
            }
            await this.NextErrorAsync(error, executionContext, cancellation).ConfigureAwait(false);
        }
    }

    public async Task NextDoneAsync(AKBExecutionContext executionContext, CancellationToken cancellation) {
        var listTarget = this.ListTarget;
        foreach (var target in listTarget) {
            if (target is IAKBFlussProcess process) {
                if (process.GetIsDone()) {
                    using (this.Lock.EnterScope()) {
                        this.ListTarget = this.ListTarget.Remove(target);
                        continue;
                    }
                }
            }
            await this.NextDoneAsync(executionContext, cancellation).ConfigureAwait(false);
        }
    }


    public async Task NextFinishAsync(CancellationToken cancellation) {
        var listTarget = this.ListTarget;
        foreach (var target in listTarget) {
            if (target is IAKBFlussProcess process) {
                if (process.GetIsDone()) {
                    using (this.Lock.EnterScope()) {
                        this.ListTarget = this.ListTarget.Remove(target);
                        continue;
                    }
                }
            }
            await this.NextFinishAsync(cancellation).ConfigureAwait(false);
        }
    }

    public IAKBFlussConnection<TValue> Connect(IAKBFlussProcess<TValue> next) {
        using (this.Lock.EnterScope()) {
            AKBFlussConnection<TValue> result = new(this, next);
            this.ListTarget = this.ListTarget.Add(result);
            return result;
        }
    }
}
public sealed class AKBFlussConnection<TValue>
    : IAKBFlussConnection<TValue> {
    private readonly AKBFlussProcessSource<TValue> _Source;
    private readonly IAKBFlussProcess<TValue> _Target;
    private bool _IsDone;

    public AKBFlussConnection(
        AKBFlussProcessSource<TValue> source,
        IAKBFlussProcess<TValue> target) {
        this._Source = source;
        this._Target = target;
    }

    public IAKBFlussProcess<TValue> GetTarget() => this._Target;

    public bool IsDone => this._IsDone;

    public async Task NextValueAsync(TValue value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._IsDone) { return; }

        await this._Target.NextValueAsync(value, executionContext, cancellation).ConfigureAwait(false);
    }

    public async Task NextErrorAsync(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this._Target.NextErrorAsync(error, executionContext, cancellation).ConfigureAwait(false);
    }

    public async Task NextDoneAsync(AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._IsDone) { return; }

        this._IsDone = true;
        await this._Target.NextDoneAsync(executionContext, cancellation).ConfigureAwait(false);
    }

    public async Task NextFinishAsync(CancellationToken cancellation) {
        await this._Target.NextFinishAsync(cancellation).ConfigureAwait(false);
    }
}

public sealed record AKBConnection<TSource, TTarget>(
        IAKBFlussProcess<TSource> Source,
        IAKBFlussProcess<TTarget> Target)
    : IAKBConnection<TSource, TTarget> {
    public IAKBFlussProcess<TSource> GetSource() => this.Source;

    public IAKBFlussProcess<TTarget> GetTarget() => this.Target;
}
