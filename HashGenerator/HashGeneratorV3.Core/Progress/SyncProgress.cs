namespace HashGeneratorV3.Core.Progress;

/// <summary>
/// <see cref="IProgress{T}"/> che invoca il gestore sul thread chiamante (a differenza di
/// <see cref="Progress{T}"/>, che passa dal SynchronizationContext). Il marshalling verso la UI
/// è delegato a <c>IUiDispatcher</c>, quindi è sostituibile nei test.
/// </summary>
internal sealed class SyncProgress<T> : IProgress<T>
{
    private readonly Action<T> _handler;

    public SyncProgress(Action<T> handler) => _handler = handler;

    public void Report(T value) => _handler(value);
}
