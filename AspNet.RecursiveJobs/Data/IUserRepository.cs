using AspNet.RecursiveJobs.Models;

namespace AspNet.RecursiveJobs.Data;

public interface IUserRepository
{
    Task<IEnumerable<User>> GetUsersWithBirthdaysTodayAsync();
}