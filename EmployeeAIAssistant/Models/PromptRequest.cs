namespace EmployeeAIAssistant.Models
{
    public class PromptRequest
    {
        public string PromptName { get; set; } = string.Empty;
        public Dictionary<string, object?> Arguments { get; set; }
            = new();
    }
}
