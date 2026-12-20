using EmployeeAIAssistant.Security;
using EmployeeAIAssistant.Services;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;
using OpenAI.Chat;

var builder = WebApplication.CreateBuilder(args);

// 1. Read OpenAI configuration
var apiKey = builder.Configuration["OpenAI:ApiKey"]
    ?? throw new InvalidOperationException(
        "OpenAI API key is missing.");

var model = builder.Configuration["OpenAI:Model"]
    ?? "gpt-4o-mini";


var signingKey = builder.Configuration["Auth:SigningKey"];

if (string.IsNullOrWhiteSpace(signingKey))
{
    throw new InvalidOperationException(
        "JWT signing key is not configured.");
}

// Employee MCP token
var employeeToken = DemoTokenFactory.CreateToken(audience: "EmployeeMCPServer",
    role: "Sales",signingKey: signingKey);


// CRM MCP token
var crmToken = DemoTokenFactory.CreateToken(audience: "CRMMCPServer",role: "Sales",
    signingKey: signingKey);


// 2. Configure MCP Client transport
var transport = new HttpClientTransport(
    new HttpClientTransportOptions
    {
        Endpoint = new Uri("http://localhost:5105/mcp"),
        TransportMode = HttpTransportMode.StreamableHttp,
        AdditionalHeaders = new Dictionary<string, string>
        {
           ["Authorization"] = $"Bearer {employeeToken}"
        }
    });

// 3. Connect to MCP Server
await using var empmcpclient =await McpClient.CreateAsync(transport);

// 4. Register MCP Client
//builder.Services.AddSingleton(empmcpclient);


// 2. Configure MCP Client transport
var crmtransport = new HttpClientTransport(
    new HttpClientTransportOptions
    {
        Endpoint = new Uri("http://localhost:5255/mcp"),
        TransportMode = HttpTransportMode.StreamableHttp,
        AdditionalHeaders = new Dictionary<string, string>
        {
            ["Authorization"] = $"Bearer {crmToken}"
        }
    });

// 3. Connect to MCP Server
await using var crmmcpclient = await McpClient.CreateAsync(crmtransport);

// 4. Register MCP Client
//builder.Services.AddSingleton(crmmcpclient);


// 5. Register MCP Connection Service
//builder.Services.AddSingleton<McpConnectionService>();

builder.Services.AddSingleton(new McpConnectionService(empmcpclient, crmmcpclient));

// 6. Configure OpenAI Chat Client
var openAIChatClient = new ChatClient(
    model,
    apiKey
).AsIChatClient();

// 7. Enable automatic function invocation
var chatClient = new ChatClientBuilder(openAIChatClient)
    .UseFunctionInvocation()
    .Build();

builder.Services.AddSingleton<IChatClient>(chatClient);

// 8. Register controllers
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<EmployeeChatService>();



var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();

await app.RunAsync();
