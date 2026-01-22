using JsonSeedingDatasetsExam.Data;
using JsonSeedingDatasetsExam.Models;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace JsonSeedingDatasetsExam.Services;

public interface IDataSeederService
{
    Task SeedDataAsync();
}

public class DataSeederService : IDataSeederService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DataSeederService> _logger;

    public DataSeederService(ApplicationDbContext context, ILogger<DataSeederService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task SeedDataAsync()
    {
        try
        {
            // Check if data already exists
            if (_context.Users.Any())
            {
                _logger.LogInformation("Database already seeded. Skipping...");
                return;
            }

            _logger.LogInformation("Starting data seeding...");

            // Load and seed users
            var usersJson = await File.ReadAllTextAsync("json-seeding-datasets-exam/users.json");
            var users = JsonSerializer.Deserialize<List<User>>(usersJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (users != null)
            {
                await _context.Users.AddRangeAsync(users);
                _logger.LogInformation($"Seeded {users.Count} users");
            }

            // Load and seed posts
            var postsJson = await File.ReadAllTextAsync("json-seeding-datasets-exam/posts.json");
            var posts = JsonSerializer.Deserialize<List<Post>>(postsJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (posts != null)
            {
                await _context.Posts.AddRangeAsync(posts);
                _logger.LogInformation($"Seeded {posts.Count} posts");
            }

            // Load and seed messages
            var messagesJson = await File.ReadAllTextAsync("json-seeding-datasets-exam/messages.json");
            var messages = JsonSerializer.Deserialize<List<Message>>(messagesJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (messages != null)
            {
                await _context.Messages.AddRangeAsync(messages);
                _logger.LogInformation($"Seeded {messages.Count} messages");
            }

            // Load and seed followers
            var followersJson = await File.ReadAllTextAsync("json-seeding-datasets-exam/followers.json");
            var followers = JsonSerializer.Deserialize<List<Follower>>(followersJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (followers != null)
            {
                await _context.Followers.AddRangeAsync(followers);
                _logger.LogInformation($"Seeded {followers.Count} followers");
            }

            await _context.SaveChangesAsync();
            _logger.LogInformation("Data seeding completed successfully!");
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error during data seeding: {ex.Message}");
            throw;
        }
    }
}
