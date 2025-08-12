using Microsoft.AspNetCore.Mvc;
using InfoMate.Backend.Services;
using InfoMate.Backend.Models;
using InfoMate.Backend.Models.DTOs;

namespace InfoMate.Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : ControllerBase
    {
        private readonly IChatService _chatService;
        private readonly ILogger<ChatController> _logger;

        public ChatController(IChatService chatService, ILogger<ChatController> logger)
        {
            _chatService = chatService;
            _logger = logger;
        }

        [HttpGet("test")]
        public ActionResult<string> TestConnection()
        {
            return Ok("API is working!");
        }

        [HttpPost]
        public async Task<ActionResult<ChatMessage>> SendMessage([FromBody] ChatRequestDto request)
        {
            try
            {
                _logger.LogInformation("Received chat message: {Message}", request.Message);
                
                if (string.IsNullOrWhiteSpace(request.Message))
                {
                    _logger.LogWarning("Received empty message");
                    return BadRequest("Message cannot be empty");
                }

                var response = await _chatService.ProcessMessageAsync(request.Message);
                _logger.LogInformation("Processed message successfully. Response ID: {Id}", response.Id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing chat message: {Message}", request.Message);
                return StatusCode(500, new { error = "An error occurred while processing your message", details = ex.Message });
            }
        }

        [HttpGet("history")]
        public async Task<ActionResult<IEnumerable<ChatMessage>>> GetChatHistory()
        {
            try
            {
                _logger.LogInformation("Retrieving chat history");
                var history = await _chatService.GetChatHistoryAsync();
                _logger.LogInformation("Retrieved {Count} messages from history", history.Count());
                return Ok(history);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving chat history");
                return StatusCode(500, new { error = "An error occurred while retrieving chat history", details = ex.Message });
            }
        }

        [HttpDelete("history")]
        public async Task<ActionResult> ClearHistory()
        {
            try
            {
                _logger.LogInformation("Clearing chat history");
                await _chatService.ClearChatHistoryAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error clearing chat history");
                return StatusCode(500, new { error = "An error occurred while clearing chat history", details = ex.Message });
            }
        }
    }
}