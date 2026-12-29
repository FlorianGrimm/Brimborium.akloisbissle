namespace Brimborium.Akloisbissle.Fluss;

public class AKBFlussProcess
    : IAKBFlussProcess {
    protected AKBFlussExecutionControlling LockDone;
    protected AKBBlockLogger BlockLogger;

    protected AKBFlussProcess(
        string name,
        AKBBlockLogger blockLogger,
        AKBFlussExecutionControlling? lockDone
        ) {
        this.Name = name;
        this.BlockLogger = blockLogger;
        this.LockDone = lockDone ?? new();
    }

    public string Name { get; }


    public AKBFlussProcessMode ProcessMode => this.LockDone.ProcessMode;
}

