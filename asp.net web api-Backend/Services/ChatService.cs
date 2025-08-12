using InfoMate.Backend.Models;
using InfoMate.Backend.Models.DTOs;
using InfoMate.Backend.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace InfoMate.Backend.Services
{
    public class ChatService : IChatService
    {
        private readonly InfoMateDbContext _context;
        private readonly IFAQService _faqService;
        private readonly ILogger<ChatService> _logger;

        public ChatService(
            InfoMateDbContext context, 
            IFAQService faqService,
            ILogger<ChatService> logger)
        {
            _context = context;
            _faqService = faqService;
            _logger = logger;
        }

        public async Task<ChatMessage> ProcessMessageAsync(string message)
        {
            try
            {
                _logger.LogInformation("Processing message: {Message}", message);

                // Get FAQ response
                var faqResponse = await _faqService.GetResponseAsync(message);
                string botResponse;

                if (faqResponse != null)
                {
                    botResponse = faqResponse.Answer;
                }
                else
                {
                    // Try to find similar FAQs based on category or keywords
                    var faqs = await _context.FAQs.ToListAsync();
                    var keywords = message.ToLower().Split(' ')
                        .Where(w => w.Length > 3)
                        .ToList();

                    var similarFaqs = faqs
                        .Where(f => 
                            keywords.Any(k => 
                                f.Question.ToLower().Contains(k) || 
                                f.Keywords.Any(kw => kw.ToLower().Contains(k)) ||
                                f.Category.ToLower().Contains(k)))
                        .Take(2)
                        .ToList();

                    if (similarFaqs.Any())
            {
                        botResponse = similarFaqs[0].Answer + "\n\nYou might also be interested in:\n";
                        foreach (var faq in similarFaqs.Skip(1))
                        {
                            botResponse += $"\n- {faq.Question}";
                        }
            }
            else
            {
                        botResponse = "I apologize, but I couldn't find a specific answer. Could you please try rephrasing your question? For example, you can ask about:\n" +
                            "- Company policies and benefits\n" +
                            "- Career growth and training\n" +
                            "- Work culture and environment\n" +
                            "- Project allocation and teams";
                    }
            }

                // Create chat message
            var chatMessage = new ChatMessage
            {
                    UserMessage = message,
                    BotResponse = botResponse,
                Timestamp = DateTime.UtcNow,
                    RelatedFAQId = faqResponse?.Id,
                    SessionId = Guid.NewGuid().ToString()
            };

                // Save message
            _context.ChatMessages.Add(chatMessage);
            await _context.SaveChangesAsync();
                _logger.LogInformation("Saved chat message with ID: {Id}", chatMessage.Id);

                return chatMessage;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing message: {Message}", message);
                throw;
            }
        }

        public async Task<IEnumerable<ChatMessage>> GetChatHistoryAsync()
        {
            try
            {
                _logger.LogInformation("Retrieving chat history");

                var messages = await _context.ChatMessages
                    .OrderBy(m => m.Timestamp)
                .ToListAsync();

                _logger.LogInformation("Retrieved {Count} messages from history", messages.Count);
                return messages;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving chat history");
                throw;
            }
        }

        public async Task<bool> ClearChatHistoryAsync()
        {
            try
            {
                _logger.LogInformation("Clearing chat history");

                var messages = await _context.ChatMessages.ToListAsync();
                _context.ChatMessages.RemoveRange(messages);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Cleared {Count} messages from history", messages.Count);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error clearing chat history");
                throw;
            }
        }
    }
}