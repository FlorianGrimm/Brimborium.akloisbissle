namespace Brimborium.Akloisbissle.Fluss;

public sealed class AKBFlussConnection<TValue>
    : IAKBFlussConnection<TValue>
    , IAKBConnection {
    private readonly IAKBFlussProcess _Source;
    private readonly IAKBFlussProcess<TValue> _Target;

    private AKBFlussProcessMode _ProcessMode;
    private Task? _TaskDone;

    public string Name => $"{this._Source.Name}-{this._Target.Name}";

    public AKBFlussConnection(
        IAKBFlussProcess source,
        IAKBFlussProcess<TValue> target) {
        if (target is not IAKBFlussProcess) {
            throw new ArgumentException("target is not IAKBFlussProcess");
        }

        this._Source = source;
        this._Target = target;
    }


    public IAKBFlussProcess GetSource() => this._Source;

    public IAKBFlussProcess GetTarget() => this._Target;

    public bool GetIsDone() => this._ProcessMode == AKBFlussProcessMode.Completed;

    public AKBFlussProcessMode ProcessMode => this._ProcessMode;

    public Task ProcessValueAsync(TValue value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._ProcessMode is AKBFlussProcessMode.Completing or AKBFlussProcessMode.Completed) {
            return Task.CompletedTask;
        } else {
            return this._Target.ProcessValueAsync(value, executionContext, cancellation);
        }
    }

    public Task ProcessErrorAsync(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation)
        => this._Target.ProcessErrorAsync(error, executionContext, cancellation);

    public async Task ProcessDoneAsync(AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._ProcessMode is AKBFlussProcessMode.Completing or AKBFlussProcessMode.Completed) {
            if (this._TaskDone is { } taskDone) {
                await taskDone;
            } else { 
                return;
            }
        } else {
            this._ProcessMode = AKBFlussProcessMode.Completing;
            this._TaskDone= this._Target.ProcessDoneAsync(executionContext, cancellation);
            await this._TaskDone;
            this._ProcessMode = AKBFlussProcessMode.Completed;
            this._TaskDone = default;

            return;
        }
    }

    public Task ProcessFinishAsync(CancellationToken cancellation)
        => this._Target.ProcessFinishAsync(cancellation);

}
