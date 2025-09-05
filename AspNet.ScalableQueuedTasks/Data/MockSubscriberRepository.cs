using AspNet.ScalableQueuedTasks.Models;

namespace AspNet.ScalableQueuedTasks.Data;

public class MockSubscriberRepository : ISubscriberRepository
{
    private readonly List<Subscriber> _subscribers = new()
    {
        new Subscriber { Id = 1, Name = "John Doe", Email = "johndoe@example.com", IsActive = true, SubscriptionDate = DateTime.Now.AddDays(-30) },
        new Subscriber { Id = 2, Name = "Jane Smith", Email = "janesmith@example.com", IsActive = true, SubscriptionDate = DateTime.Now.AddDays(-15) },
        new Subscriber { Id = 3, Name = "Bob Johnson", Email = "bobjohnson@example.com", IsActive = true, SubscriptionDate = DateTime.Now.AddDays(-7) }
    };

    public Task<IEnumerable<Subscriber>> GetActiveSubscribersAsync()
    {
        var activeSubscribers = _subscribers.Where(s => s.IsActive).ToList();
        return Task.FromResult<IEnumerable<Subscriber>>(activeSubscribers);
    }

    public Task<Subscriber?> GetSubscriberByIdAsync(int id)
    {
        var subscriber = _subscribers.FirstOrDefault(s => s.Id == id);
        return Task.FromResult(subscriber);
    }

    public Task AddSubscriberAsync(Subscriber subscriber)
    {
        subscriber.Id = _subscribers.Max(s => s.Id) + 1;
        _subscribers.Add(subscriber);
        return Task.CompletedTask;
    }

    public Task UpdateSubscriberAsync(Subscriber subscriber)
    {
        var existingSubscriber = _subscribers.FirstOrDefault(s => s.Id == subscriber.Id);
        if (existingSubscriber != null)
        {
            existingSubscriber.Name = subscriber.Name;
            existingSubscriber.Email = subscriber.Email;
            existingSubscriber.IsActive = subscriber.IsActive;
        }
        return Task.CompletedTask;
    }

    public Task DeleteSubscriberAsync(int id)
    {
        var subscriber = _subscribers.FirstOrDefault(s => s.Id == id);
        if (subscriber != null)
        {
            _subscribers.Remove(subscriber);
        }
        return Task.CompletedTask;
    }
}