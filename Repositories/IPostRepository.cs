using JsonSeedingDatasetsExam.Models;

namespace JsonSeedingDatasetsExam.Repositories;

public interface IPostRepository : IRepository<Post>
{
    Task<IEnumerable<Post>> GetByUserIdAsync(string userId);
    Task<IEnumerable<Post>> GetWithUserAsync();
}
