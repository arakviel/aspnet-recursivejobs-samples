using System.Collections.Concurrent;
using AspNet.ScalableQueuedTasks.Models;

namespace AspNet.ScalableQueuedTasks.Services;

public class TaskQueue
{
    private readonly ConcurrentQueue<EmailNotification> _queue = new();
    private readonly SemaphoreSlim _signal = new(0);

    public void Enqueue(EmailNotification emailNotification)
    {
        _queue.Enqueue(emailNotification);
        _signal.Release();
    }

    public async Task<EmailNotification> DequeueAsync(CancellationToken cancellationToken)
    {
        await _signal.WaitAsync(cancellationToken);
        
        if (_queue.TryDequeue(out var emailNotification))
        {
            return emailNotification;
        }
        
        throw new InvalidOperationException("Failed to dequeue email notification");
    }

    public int Count => _queue.Count;
}