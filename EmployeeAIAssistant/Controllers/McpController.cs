using EmployeeAIAssistant.Models;
using EmployeeAIAssistant.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ModelContextProtocol.Protocol;

namespace EmployeeAIAssistant.Controllers
{
    
    [ApiController]
    [Route("api/[controller]")]
    public class McpController : ControllerBase
    {
        private readonly McpConnectionService _mcp;

        public McpController(McpConnectionService mcp)
        {
            _mcp = mcp;
        }

        // GET api/mcp/resources
        [HttpGet("resources")]
        public async Task<IActionResult> GetResources(
            CancellationToken cancellationToken)
        {
            var resources = await _mcp.GetResourcesAsync(
                cancellationToken);

            return Ok(resources.Select(r => new
            {
                r.Name,
                r.Uri,
                r.Description,
                r.MimeType
            }));
        }

        // GET api/mcp/templates
        [HttpGet("templates")]
        public async Task<IActionResult> GetTemplates(CancellationToken cancellationToken)
        {
            var templates = await _mcp.GetResourceTemplatesAsync(
                cancellationToken);

            return Ok(templates.Select(t => new
            {
                t.Name,
                t.UriTemplate,
                t.Description,
                t.MimeType
            }));
        }

        // GET api/mcp/read?uri=hr://policies/leave
        [HttpGet("read")]
        public async Task<IActionResult> ReadResource([FromQuery] string uri,
            CancellationToken cancellationToken)
        {
            var result = await _mcp.ReadResourceAsync(
                uri,
                cancellationToken);

            var content = result.Contents
                .OfType<TextResourceContents>()
                .Select(x => new
                {
                    x.Uri,
                    x.MimeType,
                    x.Text
                });

            return Ok(content);
        }

        // GET api/mcp/prompts
        [HttpGet("prompts")]
        public async Task<IActionResult> GetPrompts(CancellationToken cancellationToken)
        {
            var prompts = await _mcp.GetPromptsAsync(
                cancellationToken);

            return Ok(prompts.Select(p => new
            {
                p.Name,
                p.Description,
                Arguments = p.ProtocolPrompt.Arguments
            }));
        }

        // POST api/mcp/prompts/execute
        [HttpPost("prompts/execute")]
        public async Task<IActionResult> ExecutePrompt([FromBody] PromptRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _mcp.GetPromptAsync(
                request.PromptName,
                request.Arguments,
                cancellationToken);

            var messages = result.Messages.Select(m => new
            {
                Role = m.Role.ToString(),
                Content = m.Content is TextContentBlock text
                    ? text.Text
                    : "[Non-text content]"
            });

            return Ok(messages);
        }

        [HttpGet("tools")]
        public async Task<IActionResult> GetTools(CancellationToken cancellationToken)
        {
            var tools = await _mcp.GetToolsAsync(cancellationToken);
            return Ok(tools.Select(t => new
            {
                t.Name,
                t.Description
            }));
        }

    }
}


