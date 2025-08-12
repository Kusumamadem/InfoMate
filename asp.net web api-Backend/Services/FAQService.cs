using InfoMate.Backend.Models;
using InfoMate.Backend.Models.DTOs;
using InfoMate.Backend.Data;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace InfoMate.Backend.Services
{
    public class FAQService : IFAQService
    {
        private readonly InfoMateDbContext _context;
        private readonly ILogger<FAQService> _logger;

        public FAQService(InfoMateDbContext context, ILogger<FAQService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<FAQ?> GetResponseAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return null;

            var faqs = await _context.FAQs.ToListAsync();
            var normalizedQuery = NormalizeText(query);
            var queryWords = normalizedQuery.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Where(w => w.Length > 2) // Only consider words longer than 2 characters
                .ToList();

            var matches = faqs
                .Select(faq => new
                {
                    FAQ = faq,
                    Score = CalculateMatchScore(queryWords, faq),
                    CommonWords = CountCommonWords(queryWords, faq)
                })
                .Where(x => x.Score > 0 || x.CommonWords > 0)
                .OrderByDescending(x => x.Score)
                .ThenByDescending(x => x.CommonWords)
                .ToList();

            var bestMatch = matches.FirstOrDefault();
            if (bestMatch != null)
            {
                _logger.LogInformation(
                    "Query: {Query}, Matched FAQ: {Question}, Score: {Score}, Common Words: {CommonWords}",
                    query,
                    bestMatch.FAQ.Question,
                    bestMatch.Score,
                    bestMatch.CommonWords);
                return bestMatch.FAQ;
            }

            // If no match found, try finding by category
            var categoryMatches = faqs
                .Where(f => queryWords.Any(w => 
                    NormalizeText(f.Category).Contains(w) || 
                    f.Keywords.Any(k => NormalizeText(k).Contains(w))))
                .OrderByDescending(f => f.Keywords.Count)
                .FirstOrDefault();

            if (categoryMatches != null)
            {
                return categoryMatches;
            }

            return null;
        }

        private string NormalizeText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            // Convert to lowercase and remove special characters
            text = text.ToLower();
            text = Regex.Replace(text, @"[^\w\s]", " ");
            text = Regex.Replace(text, @"\s+", " ").Trim();

            return text;
        }

        private int CountCommonWords(List<string> queryWords, FAQ faq)
        {
            var faqWords = new HashSet<string>();
            
            // Add words from question
            faqWords.UnionWith(NormalizeText(faq.Question)
                .Split(' ')
                .Where(w => w.Length > 2));
            
            // Add words from keywords
            foreach (var keyword in faq.Keywords)
            {
                faqWords.UnionWith(NormalizeText(keyword)
                    .Split(' ')
                    .Where(w => w.Length > 2));
            }

            // Add words from category
            faqWords.UnionWith(NormalizeText(faq.Category)
                .Split(' ')
                .Where(w => w.Length > 2));

            return queryWords.Count(w => faqWords.Contains(w));
        }

        private double CalculateMatchScore(List<string> queryWords, FAQ faq)
        {
            if (!queryWords.Any()) return 0;

            var normalizedQuestion = NormalizeText(faq.Question);
            var normalizedKeywords = faq.Keywords.Select(k => NormalizeText(k)).ToList();
            var normalizedCategory = NormalizeText(faq.Category);

            double score = 0;
            int matchedWords = 0;

            // Check for exact phrase match
            var queryPhrase = string.Join(" ", queryWords);
            if (normalizedQuestion.Contains(queryPhrase))
            {
                return 1.0; // Perfect match
            }

            foreach (var word in queryWords)
            {
                bool wordMatched = false;

                // Question matches (highest priority)
                if (normalizedQuestion.Contains(word))
                {
                    score += 0.4;
                    wordMatched = true;
                }

                // Keyword matches (medium priority)
                if (normalizedKeywords.Any(k => k.Contains(word)))
                {
                    score += 0.3;
                    wordMatched = true;
                }

                // Category matches (lower priority)
                if (normalizedCategory.Contains(word))
                {
                    score += 0.2;
                    wordMatched = true;
                }

                if (wordMatched)
                {
                    matchedWords++;
                }
            }

            // Calculate match percentage
            double matchPercentage = (double)matchedWords / queryWords.Count;

            // Boost score based on match percentage
            if (matchPercentage >= 0.8) // 80% or more words match
            {
                score *= 2.0;
            }
            else if (matchPercentage >= 0.5) // 50% or more words match
            {
                score *= 1.5;
            }

            // Check for key phrase matches in keywords
            foreach (var keyword in faq.Keywords)
            {
                if (queryPhrase.Contains(NormalizeText(keyword)) || 
                    NormalizeText(keyword).Contains(queryPhrase))
                {
                    score += 0.3;
                }
            }

            return Math.Min(score, 1.0); // Cap score at 1.0
        }

        public async Task<IEnumerable<FAQ>> GetAllFAQsAsync()
        {
            return await _context.FAQs.ToListAsync();
        }

        public async Task<FAQ?> GetFAQByIdAsync(int id)
        {
            return await _context.FAQs.FindAsync(id);
        }

        public async Task<FAQ> CreateFAQAsync(FAQDto faqDto)
        {
            try
            {
                var faq = new FAQ
                {
                    Question = faqDto.Question,
                    Answer = faqDto.Answer,
                    Category = faqDto.Category,
                    Keywords = faqDto.Keywords ?? new List<string>()
                };

                _context.FAQs.Add(faq);
                await _context.SaveChangesAsync();
                _logger.LogInformation("Created new FAQ with ID: {Id}", faq.Id);

                return faq;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating FAQ");
                throw;
            }
        }

        public async Task<FAQ?> UpdateFAQAsync(int id, FAQDto faqDto)
        {
            try
            {
                var faq = await _context.FAQs.FindAsync(id);
                if (faq == null)
                {
                    _logger.LogWarning("FAQ not found for update: {Id}", id);
                    return null;
                }

                faq.Question = faqDto.Question;
                faq.Answer = faqDto.Answer;
                faq.Category = faqDto.Category;
                faq.Keywords = faqDto.Keywords ?? new List<string>();

                await _context.SaveChangesAsync();
                _logger.LogInformation("Updated FAQ: {Id}", id);

                return faq;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating FAQ: {Id}", id);
                throw;
            }
        }

        public async Task<bool> DeleteFAQAsync(int id)
        {
            try
            {
                var faq = await _context.FAQs.FindAsync(id);
                if (faq == null)
                {
                    _logger.LogWarning("FAQ not found for deletion: {Id}", id);
                    return false;
                }

                _context.FAQs.Remove(faq);
                await _context.SaveChangesAsync();
                _logger.LogInformation("Deleted FAQ: {Id}", id);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting FAQ: {Id}", id);
                throw;
            }
        }

        public async Task<IEnumerable<string>> GetCategoriesAsync()
        {
            return await _context.FAQs
                .Select(f => f.Category)
                .Distinct()
                .ToListAsync();
        }

        public async Task<IEnumerable<FAQ>> SearchFAQsAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return new List<FAQ>();

            var faqs = await _context.FAQs.ToListAsync();
            var normalizedQuery = NormalizeText(searchTerm);
            var queryWords = normalizedQuery.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Where(w => w.Length > 2)
                .ToList();

            var matches = faqs
                .Select(faq => new
                {
                    FAQ = faq,
                    Score = CalculateMatchScore(queryWords, faq),
                    CommonWords = CountCommonWords(queryWords, faq)
                })
                .Where(x => x.Score > 0 || x.CommonWords > 0)
                .OrderByDescending(x => x.Score)
                .ThenByDescending(x => x.CommonWords)
                .Select(x => x.FAQ)
                .ToList();

            _logger.LogInformation("Search term: {SearchTerm}, Results found: {Count}", searchTerm, matches.Count);
            return matches;
        }
    }
}