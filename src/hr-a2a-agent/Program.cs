using A2A;
using A2A.AspNetCore;
using A2A.V0_3Compat;
using Azure.AI.Projects;
using Azure.Identity;
using Microsoft.Agents.AI;
using ModelContextProtocol.Client;

const string AgentName = "hr-agent";
const string Instructions = """
    You are an HR assistant. Answer questions about employees, their roles, languages and skills,
    and assign employees to shifts. Always use the HR tools for facts about people; never invent employees.
    Confirm before removing an employee. Keep answers short.
    """;

var builder = WebApplication.CreateBuilder(args);

var endpoint = builder.Configuration["FOUNDRY_PROJECT_ENDPOINT"]
    ?? throw new InvalidOperationException("FOUNDRY_PROJECT_ENDPOINT is not set.");
var model = builder.Configuration["FOUNDRY_MODEL"] ?? "gpt-5-mini";
var hrMcpUrl = builder.Configuration["HR_MCP_URL"]
    ?? throw new InvalidOperationException("HR_MCP_URL is not set.");
var publicBaseUrl = (builder.Configuration["PUBLIC_BASE_URL"] ?? "http://localhost:8088").TrimEnd('/');

var mcpClient = await McpClient.CreateAsync(new HttpClientTransport(new HttpClientTransportOptions
{
    Endpoint = new Uri(hrMcpUrl)
}));
var hrTools = await mcpClient.ListToolsAsync();

builder.Services.AddKeyedSingleton<AIAgent>(AgentName, (sp, _) =>
    new AIProjectClient(new Uri(endpoint), new DefaultAzureCredential())
        .AsAIAgent(
            model: model,
            instructions: Instructions,
            name: AgentName,
            tools: [.. hrTools]));

builder.AddA2AServer(AgentName);

var app = builder.Build();

var a2aServer = app.Services.GetRequiredKeyedService<A2AServer>(AgentName);

app.MapA2AWithV03Compat(a2aServer, "/a2a/hr-agent");

app.MapAgentCardGetWithV03Compat(() => Task.FromResult(new AgentCard
{
    Name = "HR Agent",
    Description = "Answers HR questions about employees: who works here, their current roles, spoken languages and skills. Can add, update and remove employees and assign them to 8-hour shifts, using the HR MCP server.",
    Version = "1.0",
    DefaultInputModes = ["text"],
    DefaultOutputModes = ["text"],
    Capabilities = new AgentCapabilities { Streaming = false },
    Skills =
    [
        new A2A.AgentSkill
        {
            Id = "find-employees",
            Name = "Find employees",
            Description = "List all employees or search by name, email, skill or current role.",
            Tags = ["hr", "employees", "search"],
            Examples = ["Who speaks Spanish?", "List all employees with the role chef."]
        },
        new A2A.AgentSkill
        {
            Id = "manage-employees",
            Name = "Manage employees",
            Description = "Add a new employee, update an existing employee by email, or remove an employee.",
            Tags = ["hr", "employees", "onboarding"],
            Examples = ["Add Jane Doe, jane@contoso.com, as a waiter who speaks English and German."]
        },
        new A2A.AgentSkill
        {
            Id = "assign-shifts",
            Name = "Assign shifts",
            Description = "Assign an employee to an 8-hour shift by name, date and position.",
            Tags = ["hr", "shifts", "scheduling"],
            Examples = ["Put Anna on the bar shift on 2026-12-10 starting at 14:00."]
        }
    ],
    SupportedInterfaces =
    [
        new AgentInterface
        {
            Url = $"{publicBaseUrl}/a2a/hr-agent",
            ProtocolBinding = ProtocolBindingNames.JsonRpc,
            ProtocolVersion = "1.0"
        },
        new AgentInterface
        {
            Url = $"{publicBaseUrl}/a2a/hr-agent",
            ProtocolBinding = ProtocolBindingNames.HttpJson,
            ProtocolVersion = "1.0"
        }
    ]
}));

app.Run();
