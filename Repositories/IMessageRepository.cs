using JsonSeedingDatasetsExam.Models;

namespace JsonSeedingDatasetsExam.Repositories;

public interface IMessageRepository : IRepository<Message>
{
    Task<IEnumerable<Message>> GetBySenderIdAsync(string senderId);
    Task<IEnumerable<Message>> GetByReceiverIdAsync(string receiverId);
    Task<IEnumerable<Message>> GetConversationAsync(string userId1, string userId2);
}
