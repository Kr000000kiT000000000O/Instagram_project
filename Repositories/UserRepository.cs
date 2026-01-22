using JsonSeedingDatasetsExam.Data;
using JsonSeedingDatasetsExam.Models;
using Microsoft.EntityFrameworkCore;

namespace JsonSeedingDatasetsExam.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(ApplicationDbContext context) : base(context) { }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<IEnumerable<User>> GetWithPostsAsync()
    {
        return await _context.Users.Include(u => u.Posts).ToListAsync();
    }
}
