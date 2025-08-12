using InfoMate.Backend.Models;
using InfoMate.Backend.Models.DTOs;
using InfoMate.Backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace InfoMate.Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FAQController : ControllerBase
    {
        private readonly IFAQService _faqService;

        public FAQController(IFAQService faqService)
        {
            _faqService = faqService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<FAQDto>>> GetAllFAQs()
        {
            var faqs = await _faqService.GetAllFAQsAsync();
            return Ok(faqs.Select(MapToDto));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<FAQDto>> GetFAQ(int id)
        {
            var faq = await _faqService.GetFAQByIdAsync(id);
            if (faq == null)
                return NotFound();

            return Ok(MapToDto(faq));
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<FAQDto>>> SearchFAQs([FromQuery] string query)
        {
            var faqs = await _faqService.SearchFAQsAsync(query);
            return Ok(faqs.Select(MapToDto));
        }

        [HttpGet("categories")]
        public async Task<ActionResult<IEnumerable<string>>> GetCategories()
        {
            var categories = await _faqService.GetCategoriesAsync();
            return Ok(categories);
        }

        [HttpPost]
        public async Task<ActionResult<FAQDto>> CreateFAQ([FromBody] FAQDto faqDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdFaq = await _faqService.CreateFAQAsync(faqDto);
            return CreatedAtAction(nameof(GetFAQ), new { id = createdFaq.Id }, MapToDto(createdFaq));
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<FAQDto>> UpdateFAQ(int id, [FromBody] FAQDto faqDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updatedFaq = await _faqService.UpdateFAQAsync(id, faqDto);
            if (updatedFaq == null)
                return NotFound();

            return Ok(MapToDto(updatedFaq));
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteFAQ(int id)
        {
            var result = await _faqService.DeleteFAQAsync(id);
            if (!result)
                return NotFound();

            return NoContent();
        }

        private static FAQDto MapToDto(FAQ faq)
        {
            return new FAQDto
            {
                Id = faq.Id,
                Question = faq.Question,
                Answer = faq.Answer,
                Category = faq.Category,
                Keywords = faq.Keywords
            };
        }
    }
}