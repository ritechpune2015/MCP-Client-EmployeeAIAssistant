using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

namespace EmployeeAIAssistant.Services
{
    public class McpConnectionService
    {
        private readonly McpClient _client;

        public McpConnectionService(McpClient client)
        {
            _client = client;
        }

        public async Task<IList<McpClientTool>> GetToolsAsync(
            CancellationToken cancellationToken = default)
        {
            return await _client.ListToolsAsync(
                cancellationToken: cancellationToken);
        }


        // Discover Resources
        public async Task<IList<McpClientResource>> GetResourcesAsync(CancellationToken cancellationToken = default)
        {
            return await _client.ListResourcesAsync(cancellationToken: cancellationToken);
        }

        // Discover Resource Templates
        public async Task<IList<McpClientResourceTemplate>>
            GetResourceTemplatesAsync(CancellationToken cancellationToken = default)
        {
            return await _client.ListResourceTemplatesAsync(cancellationToken: cancellationToken);
        }

        // Read a Resource
        public async Task<ReadResourceResult> ReadResourceAsync(
            string uri,
            CancellationToken cancellationToken = default)
        {
            return await _client.ReadResourceAsync(uri,cancellationToken: cancellationToken);
        }

        // Discover Prompts
        public async Task<IList<McpClientPrompt>> GetPromptsAsync(
            CancellationToken cancellationToken = default)
        {
            return await _client.ListPromptsAsync(cancellationToken: cancellationToken);
        }

        // Retrieve a Prompt
        public async Task<GetPromptResult> GetPromptAsync(
            string promptName,
            Dictionary<string, object?>? arguments = null,
            CancellationToken cancellationToken = default)
        {
            return await _client.GetPromptAsync(
                promptName,
                arguments,
                cancellationToken: cancellationToken);
        }

    }
}
