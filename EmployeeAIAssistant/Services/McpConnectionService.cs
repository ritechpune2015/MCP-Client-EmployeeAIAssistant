using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

namespace EmployeeAIAssistant.Services
{
    public class McpConnectionService
    {
        private readonly McpClient _employeeClient;
        private readonly McpClient _crmClient;
        public McpConnectionService(McpClient employeeClient, McpClient crmClient)
        {
            _employeeClient = employeeClient;
            _crmClient = crmClient;
        }
        // Get tools from both MCP Servers
        public async Task<IList<McpClientTool>> GetToolsAsync(CancellationToken cancellationToken = default)
        {
            var employeeTools = await _employeeClient.ListToolsAsync(cancellationToken: cancellationToken);
           
            var crmTools = await _crmClient.ListToolsAsync(cancellationToken: cancellationToken);
            
            var allTools = employeeTools.Concat(crmTools).ToList();

            return allTools;
        }
        // Resources are currently provided by Employee MCP Server
        public async Task<IList<McpClientResource>> GetResourcesAsync(CancellationToken cancellationToken = default)
        {
            return await _employeeClient.ListResourcesAsync(cancellationToken: cancellationToken);
        }

        public async Task<IList<McpClientResourceTemplate>>
            GetResourceTemplatesAsync(CancellationToken cancellationToken = default)
        {
            return await _employeeClient.ListResourceTemplatesAsync(
                cancellationToken: cancellationToken);
        }

        public async Task<ReadResourceResult> ReadResourceAsync(
            string uri, CancellationToken cancellationToken = default)
        {
            return await _employeeClient.ReadResourceAsync(
                uri,
                cancellationToken: cancellationToken);
        }
        // Prompts are currently provided by Employee MCP Server
        public async Task<IList<McpClientPrompt>> GetPromptsAsync(
            CancellationToken cancellationToken = default)
        {
            return await _employeeClient.ListPromptsAsync(
                cancellationToken: cancellationToken);
        }
        public async Task<GetPromptResult> GetPromptAsync(
            string promptName,
            Dictionary<string, object?>? arguments = null,
            CancellationToken cancellationToken = default)
        {
            return await _employeeClient.GetPromptAsync(
                promptName,
                arguments,
                cancellationToken: cancellationToken);
        }
    }

}
