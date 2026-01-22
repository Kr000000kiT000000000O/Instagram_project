using JsonSeedingDatasetsExam.Models;

namespace JsonSeedingDatasetsExam.Repositories;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByUsernameAsync(string username);
    Task<User?> GetByEmailAsync(string email);
    Task<IEnumerable<User>> GetWithPostsAsync();
}
