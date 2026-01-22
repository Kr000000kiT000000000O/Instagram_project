using JsonSeedingDatasetsExam.Models;

namespace JsonSeedingDatasetsExam.Repositories;

public interface IFollowerRepository : IRepository<Follower>
{
    Task<IEnumerable<Follower>> GetFollowersAsync(string userId);
    Task<IEnumerable<Follower>> GetFollowingAsync(string userId);
    Task<Follower?> GetFollowshipAsync(string followerId, string followingId);
}
