namespace Brimborium.Akloisbissle.Blocks;

public interface IAKBResultSink<T> : IAKBConnectionPoint {
    /// <summary>
    /// Information if is connected.
    /// </summary>
    /// <returns>true if is connected.</returns>
    bool GetResultSinkIsConnected();

    /// <summary>
    /// Connect this result sink to the next parameter source. The connection is established and the next parameter source is informed about the connection.
    /// </summary>
    /// <param name="nextParameterSource">the next parameter source to connect to.</param>
    /// <returns>A disposable that can be used to disconnect the connection.</returns>
    IDisposable ConnectTo(IAKBParameterSource<T> nextParameterSource);
}

public interface IAKBNextSink<T> 
    : IAKBConnectionPoint
    , IAKBNextBlock<T> 
    , IAKBResultSink<T> {
}