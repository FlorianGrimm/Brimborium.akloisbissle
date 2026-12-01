namespace Brimborium.Akloisbissle;

public interface IAKBLogger {
    Task LogProcessValue<T>(T value, IAKBConnectionPoint connectionPoint);
    Task LogProcessError(Exception error, IAKBConnectionPoint connectionPoint);
    Task LogProcessDone(bool force, IAKBConnectionPoint connectionPoint);
}
