using System.ComponentModel.DataAnnotations;

namespace InfoMate.Backend.Models.DTOs
{
    public class ChatRequestDto
    {
        [Required]
        public string Message { get; set; } = string.Empty;
    }
}