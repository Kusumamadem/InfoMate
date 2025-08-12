using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InfoMate.Backend.Models
{
    public class ChatMessage
    {
        [Key]
        public int Id { get; set; }

        public string? SessionId { get; set; }

        [Required]
        public string UserMessage { get; set; } = string.Empty;

        public string? BotResponse { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        public int? RelatedFAQId { get; set; }
    }
}