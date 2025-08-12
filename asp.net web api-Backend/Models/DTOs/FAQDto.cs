using System.ComponentModel.DataAnnotations;

namespace InfoMate.Backend.Models.DTOs
{
    public class FAQDto
    {
        public int Id { get; set; }

        [Required]
        public string Question { get; set; } = string.Empty;

        [Required]
        public string Answer { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public List<string> Keywords { get; set; } = new List<string>();
    }
}