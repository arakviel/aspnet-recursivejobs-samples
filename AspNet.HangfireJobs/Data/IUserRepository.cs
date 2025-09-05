using AspNet.HangfireJobs.Models;

namespace AspNet.HangfireJobs.Data;

public interface IUserRepository
{
    Task<IEnumerable<User>> GetUsersWithBirthdaysTodayAsync();
}