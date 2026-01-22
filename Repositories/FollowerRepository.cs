using JsonSeedingDatasetsExam.Data;
using JsonSeedingDatasetsExam.Models;
using Microsoft.EntityFrameworkCore;

namespace JsonSeedingDatasetsExam.Repositories;

public class FollowerRepository : Repository<Follower>, IFollowerRepository
{
    public FollowerRepository(ApplicationDbContext context) : base(context) { }

    public async Task<IEnumerable<Follower>> GetFollowersAsync(string userId)
    {
        return await _context.Followers
            .Where(f => f.FollowingId == userId)
            .Include(f => f.FollowerUser)
            .ToListAsync();
    }

    public async Task<IEnumerable<Follower>> GetFollowingAsync(string userId)
    {
        return await _context.Followers
            .Where(f => f.FollowerId == userId)
            .Include(f => f.FollowingUser)
            .ToListAsync();
    }

    public async Task<Follower?> GetFollowshipAsync(string followerId, string followingId)
    {
        return await _context.Followers
            .FirstOrDefaultAsync(f => f.FollowerId == followerId && f.FollowingId == followingId);
    }
}
