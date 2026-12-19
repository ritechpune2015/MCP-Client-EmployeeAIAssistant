using EmployeeAIAssistant.Models;
using EmployeeAIAssistant.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeAIAssistant.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly EmployeeChatService _chatService;

        public ChatController(EmployeeChatService chatService)
        {
            _chatService = chatService;
        }

        [HttpPost]
        public async Task<IActionResult> Ask(
            [FromBody] ChatRequest request,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Question))
            {
                return BadRequest("Question is required.");
            }

            var answer = await _chatService.AskAsync(
                request.Question,
                cancellationToken);

            return Ok(new
            {
                Question = request.Question,
                Answer = answer
            });
        }


        [HttpPost("leave-policy")]
        public async Task<IActionResult> AskLeavePolicy([FromBody] ChatRequest request, CancellationToken cancellationToken)
        {
            var answer = await _chatService.AskWithLeavePolicyAsync(request.Question,cancellationToken);

            return Ok(new
            {
                Question = request.Question,
                Answer = answer
            });
        }

        [HttpGet("employee-report/{employeeId:int}")]
        public async Task<IActionResult> GenerateEmployeeReport(int employeeId,
    CancellationToken cancellationToken)
        {
            var answer = await _chatService.GenerateEmployeeReportAsync(
                employeeId,
                cancellationToken);

            return Ok(new
            {
                EmployeeId = employeeId,
                Report = answer
            });
        }

    }

}
