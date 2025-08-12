using InfoMate.Backend.Models;
using InfoMate.Backend.Models.DTOs;

namespace InfoMate.Backend.Services
{
    public interface IFAQService
    {
        Task<FAQ?> GetResponseAsync(string query);
        Task<IEnumerable<FAQ>> GetAllFAQsAsync();
        Task<FAQ?> GetFAQByIdAsync(int id);
        Task<IEnumerable<FAQ>> SearchFAQsAsync(string searchTerm);
        Task<IEnumerable<string>> GetCategoriesAsync();
        Task<FAQ> CreateFAQAsync(FAQDto faqDto);
        Task<FAQ?> UpdateFAQAsync(int id, FAQDto faqDto);
        Task<bool> DeleteFAQAsync(int id);
    }
}