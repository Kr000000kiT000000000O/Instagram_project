using JsonSeedingDatasetsExam.Data;
using JsonSeedingDatasetsExam.Models;
using Microsoft.EntityFrameworkCore;

namespace JsonSeedingDatasetsExam.Repositories;

public class PostRepository : Repository<Post>, IPostRepository
{
    public PostRepository(ApplicationDbContext context) : base(context) { }

    public async Task<IEnumerable<Post>> GetByUserIdAsync(string userId)
    {
        return await _context.Posts.Where(p => p.UserId == userId).ToListAsync();
    }

    public async Task<IEnumerable<Post>> GetWithUserAsync()
    {
        return await _context.Posts.Include(p => p.User).ToListAsync();
    }
}
