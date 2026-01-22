using JsonSeedingDatasetsExam.Data;
using JsonSeedingDatasetsExam.Models;
using Microsoft.EntityFrameworkCore;

namespace JsonSeedingDatasetsExam.Repositories;

public class MessageRepository : Repository<Message>, IMessageRepository
{
    public MessageRepository(ApplicationDbContext context) : base(context) { }

    public async Task<IEnumerable<Message>> GetBySenderIdAsync(string senderId)
    {
        return await _context.Messages.Where(m => m.SenderId == senderId).ToListAsync();
    }

    public async Task<IEnumerable<Message>> GetByReceiverIdAsync(string receiverId)
    {
        return await _context.Messages.Where(m => m.ReceiverId == receiverId).ToListAsync();
    }

    public async Task<IEnumerable<Message>> GetConversationAsync(string userId1, string userId2)
    {
        return await _context.Messages
            .Where(m => (m.SenderId == userId1 && m.ReceiverId == userId2) ||
                        (m.SenderId == userId2 && m.ReceiverId == userId1))
            .OrderBy(m => m.CreatedAt)
            .ToListAsync();
    }
}
