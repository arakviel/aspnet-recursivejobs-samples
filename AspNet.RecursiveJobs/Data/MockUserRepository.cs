using AspNet.RecursiveJobs.Models;

namespace AspNet.RecursiveJobs.Data;

public class MockUserRepository : IUserRepository
{
    public Task<IEnumerable<User>> GetUsersWithBirthdaysTodayAsync()
    {
        // In a real application, this would query a database
        // For demonstration, we'll return a mock list with some users having today as their birthday
        var today = DateOnly.FromDateTime(DateTime.Today);
        
        // This is just sample data - in a real app, you would query your database
        var users = new List<User>
        {
            new User { Id = 1, Name = "John Doe", Email = "arakviel.smidt@pm.me", BirthDate = new DateOnly(1990, 9, 5) },
            new User { Id = 2, Name = "Jane Smith", Email = "insider.smidt@gmail.com", BirthDate = new DateOnly(1985, 9, 5) }
        }.Where(u => u.BirthDate.Month == today.Month && u.BirthDate.Day == today.Day).ToList();

        return Task.FromResult<IEnumerable<User>>(users);
    }
}