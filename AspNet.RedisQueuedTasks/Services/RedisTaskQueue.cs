using AspNet.RedisQueuedTasks.Models;
using Newtonsoft.Json;
using StackExchange.Redis;

namespace AspNet.RedisQueuedTasks.Services;

public class RedisTaskQueue
{
    private readonly IConnectionMultiplexer _redis;
    private readonly string _queueName;

    public RedisTaskQueue(IConnectionMultiplexer redis, string queueName = "email_notifications")
    {
        _redis = redis;
        _queueName = queueName;
    }

    public async Task EnqueueAsync(EmailNotification emailNotification)
    {
        var db = _redis.GetDatabase();
        var json = JsonConvert.SerializeObject(emailNotification);
        await db.ListLeftPushAsync(_queueName, json);
    }

    public async Task<EmailNotification?> DequeueAsync()
    {
        var db = _redis.GetDatabase();
        var json = await db.ListRightPopAsync(_queueName);
        
        if (json.HasValue)
        {
            return JsonConvert.DeserializeObject<EmailNotification>(json!);
        }
        
        return null;
    }

    public async Task<long> GetQueueLengthAsync()
    {
        var db = _redis.GetDatabase();
        return await db.ListLengthAsync(_queueName);
    }
}