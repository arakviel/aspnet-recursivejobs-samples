using AspNet.QueuedTasks.Models;

namespace AspNet.QueuedTasks.Data;

public interface ISubscriberRepository
{
    Task<IEnumerable<Subscriber>> GetActiveSubscribersAsync();
    Task<Subscriber?> GetSubscriberByIdAsync(int id);
    Task AddSubscriberAsync(Subscriber subscriber);
    Task UpdateSubscriberAsync(Subscriber subscriber);
    Task DeleteSubscriberAsync(int id);
}