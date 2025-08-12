using InfoMate.Backend.Models;

namespace InfoMate.Backend.Services
{
    public interface IChatService
    {
        Task<ChatMessage> ProcessMessageAsync(string message);
        Task<IEnumerable<ChatMessage>> GetChatHistoryAsync();
        Task<bool> ClearChatHistoryAsync();
    }
}