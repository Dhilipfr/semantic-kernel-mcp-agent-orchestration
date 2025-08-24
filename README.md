# Agent Orchestration & MCP Tools (.NET 9)

This repository demonstrates agent orchestration using Microsoft Semantic Kernel and Model Context Protocol (MCP) tools, targeting .NET 9. It provides a multi-agent system for engagement and team management, with extensible endpoints and OpenAI model integration.

## Projects

- **AgentOrchestrationUsingSemanticKernel**: Orchestrates agents using Semantic Kernel, connects to MCP endpoints, and provides a console interface for user prompts.
- **mcpserver**: Hosts MCP tools and endpoints, exposing engagement-related functions via SSE transport.
- **TeamManagementMCP**: Hosts team management MCP tools and endpoints, exposing team management functions via SSE transport.

## Features

- .NET 9 solution with C# 13
- Multi-agent orchestration using Semantic Kernel
- Integration with MCP endpoints via SSE
- Dynamic tool loading for agents
- Console-based interactive prompt for user queries
- Loader animation for AI response feedback
- Extensible architecture for adding new agents/tools

## Architecture

- **KernelBuilder**: Configures Semantic Kernel with OpenAI model connector
- **Agents**: EngagementAgent and TeamManagementAgent, each loading tools from their respective MCP endpoints
- **Orchestration**: ConcurrentOrchestration coordinates agent responses
- **Runtime**: InProcessRuntime executes agents
- **MCP Tools**: Provided by mcpserver and TeamManagementMCP projects

## Getting Started

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Access to MCP endpoints (update URLs as needed)
- Valid GitHub AI token (update in KernelBuilder.cs)

### Build & Run

```sh
dotnet restore
dotnet build
dotnet run --project AgentOrchestrationUsingSemanticKernel/AgentOrchestrationUsingSemanticKernel.csproj
```

### Usage

1. Start the application.
2. Enter a prompt (e.g., "I need to know the list of component engagements for this 'orion usa' group engagement and I need user list").
3. View orchestrated agent responses in the console.
4. Type `exit` to quit.

## Configuration

Edit `KernelBuilder.cs` to set your model name, endpoint, and GitHub token:

```csharp
public static string ModelName => "openai/gpt-4o-mini";
public static string Endpoint => "https://models.github.ai/inference";
public static string GitHubToken => "<your-github-token>";
```

## Project Structure

- `AgentOrchestrationUsingSemanticKernel/Program.cs`: Main orchestration logic and console interface
- `AgentOrchestrationUsingSemanticKernel/KernelBuilder.cs`: Kernel and model configuration
- `mcpserver/Tools.cs`, `TeamManagementMCP/ManagementTools.cs`: MCP tool definitions
- `mcpserver/Controllers/WeatherForecastController.cs`, `TeamManagementMCP/Controllers/WeatherForecastController.cs`: Example controllers

## Dependencies

- Microsoft.SemanticKernel
- AzureAI.Community.SK.Connector.GitHub.Models
- ModelContextProtocol

See each `.csproj` for full package list.

## Security Notice

**Do not commit real API tokens or secrets to public repositories.**
Update the `GitHubToken` value before production use.

## Contributing

Pull requests are welcome. For major changes, please open an issue first to discuss what you would like to change.

## License

This project is licensed under the MIT License.

---

*Powered by Microsoft Semantic Kernel and MCP Tools.*
