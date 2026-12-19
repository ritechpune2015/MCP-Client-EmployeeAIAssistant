using Microsoft.Extensions.AI;
using ModelContextProtocol.Protocol;

namespace EmployeeAIAssistant.Services
{
    public class EmployeeChatService
    {
        private readonly IChatClient _chatClient;
        private readonly McpConnectionService _mcpConnection;

        public EmployeeChatService(
            IChatClient chatClient,
            McpConnectionService mcpConnection)
        {
            _chatClient = chatClient;
            _mcpConnection = mcpConnection;
        }

        public async Task<string> AskAsync(string question,
            CancellationToken cancellationToken = default)
        {
            // 1. Discover MCP tools
            var tools = await _mcpConnection.GetToolsAsync(cancellationToken);

            // 2. Prepare conversation messages
            List<ChatMessage> messages =
            [
                new ChatMessage(
                ChatRole.System,
                """
                You are an Employee Management AI Assistant.

                Use the available tools whenever employee
                information is required.

                Never invent employee information.

                Use the returned tool results to answer
                the user's questions accurately.

                You may calculate totals and summarize
                information using the returned data.
                """
            ),

            new ChatMessage(
                ChatRole.User,
                question
            )
            ];

            // 3. Make MCP tools available to the LLM
            var options = new ChatOptions
            {
                Tools = [.. tools]
            };

            // 4. Send request to OpenAI
            // Function invocation middleware will execute
            // selected MCP tools automatically.

            var response = await _chatClient.GetResponseAsync(
                messages, options, cancellationToken);

            // 5. Return final response
            return response.Text ?? string.Empty;
        }

   public async Task<string> AskWithLeavePolicyAsync(string question,
    CancellationToken cancellationToken = default)
        {
            // 1. Read HR Leave Policy Resource
            var resource = await _mcpConnection.ReadResourceAsync("hr://policies/leave", cancellationToken);

            // 2. Extract Resource content
            var policyContent = string.Join("\n",
                resource.Contents
                    .OfType<TextResourceContents>()
                    .Select(x => x.Text));

            // 3. Discover available MCP Tools
            var tools = await _mcpConnection.GetToolsAsync(
                cancellationToken);

            // 4. Prepare LLM messages
            List<ChatMessage> messages =
            [
                new ChatMessage(
            ChatRole.System,
            """
            You are an HR policy assistant.

            Answer questions using the provided
            company policy information.

            Do not invent policy rules.
            If information is unavailable,
            clearly mention that.
            """
        ),

        new ChatMessage(
            ChatRole.User,
            $"""
            COMPANY LEAVE POLICY:

            {policyContent}

            USER QUESTION:

            {question}
            """
        )
            ];

            // 5. Supply tools if needed
            var options = new ChatOptions
            {
                Tools = [.. tools]
            };

            // 6. Generate response
            var response = await _chatClient.GetResponseAsync(
                messages,
                options,
                cancellationToken);

            return response.Text ?? string.Empty;
        }


        public async Task<string> GenerateEmployeeReportAsync(int employeeId,
    CancellationToken cancellationToken = default)
        {
            // 1. Retrieve MCP Prompt
            var prompt = await _mcpConnection.GetPromptAsync("generate_employee_performance_report",
                new Dictionary<string, object?>
                {
                    ["employeeId"] = employeeId
                },
                cancellationToken);

            // 2. Discover MCP Tools
            var tools = await _mcpConnection.GetToolsAsync(
                cancellationToken);

            // 3. Convert prompt messages into AI messages
            List<ChatMessage> messages =
            [
                new ChatMessage(
            ChatRole.System,
            """
            You are an HR assistant.

            Use available employee tools whenever
            actual employee information is required.

            Never invent performance data.
            """
        )
            ];

            foreach (var message in prompt.Messages)
            {
                if (message.Content is TextContentBlock text)
                {
                    messages.Add(
                        new ChatMessage(
                            ChatRole.User,
                            text.Text));
                }
            }

            // 4. Supply MCP Tools
            var options = new ChatOptions
            {
                Tools = [.. tools]
            };

            // 5. Generate performance report
            var response = await _chatClient.GetResponseAsync(
                messages,
                options,
                cancellationToken);

            return response.Text ?? string.Empty;
        }

    }

}
