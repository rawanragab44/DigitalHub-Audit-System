using DigitalHub.Application.Interfaces.IBackgroundServices;
using DigitalHub.Domain.Entities;
using System.Collections.Concurrent;

namespace DigitalHub.Infrastructure.BackgroundServices;

public class AuditQueue : IAuditQueue
{
    private readonly ConcurrentQueue<AuditLog> _queue = new();
    private readonly SemaphoreSlim _signal = new(0);

    public void QueueAuditLog(AuditLog log)
    {
        _queue.Enqueue(log);
        _signal.Release(); 
    }

    public async Task<AuditLog> DequeueAsync(CancellationToken cancellationToken)
    {
        await _signal.WaitAsync(cancellationToken);
        _queue.TryDequeue(out var log);
        return log!;
    }
}
