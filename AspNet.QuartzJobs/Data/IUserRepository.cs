using AspNet.QuartzJobs.Models;

namespace AspNet.QuartzJobs.Data;

public interface IUserRepository
{
    Task<IEnumerable<User>> GetUsersWithBirthdaysTodayAsync();
}