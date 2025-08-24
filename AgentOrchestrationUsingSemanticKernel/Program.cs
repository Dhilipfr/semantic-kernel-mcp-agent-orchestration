#pragma warning disable SKEXP0110 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
#pragma warning disable SKEXP0001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.

using AgentOrchestrationUsingSemanticKernel;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Agents;
using Microsoft.SemanticKernel.Agents.Orchestration.Concurrent;
using Microsoft.SemanticKernel.Agents.Runtime.InProcess;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using ModelContextProtocol.Client;

const string ENGAGEMENT_MCP_HOSTURL = "http://localhost:5174";
const string TEAM_MANAGEMENT_MCP_HOSTURL = "http://localhost:5279";
const string PROMPT = "I need to know the list of component engagements for this 'orion usa' group engagement and I need user list";

Console.ForegroundColor = ConsoleColor.White;
Console.WriteLine("KPMG Agentic orchestration using MCP Tools\n");

var kernel = KernelBuilder.Create();

var engagementAgent = await CreateEngagementAgent(kernel);
var teamManagementAgent = await CreateTeamManagementAgent(kernel);

var orchestration = new ConcurrentOrchestration(engagementAgent, teamManagementAgent);

var inProcessRuntime = new InProcessRuntime();
await inProcessRuntime.StartAsync();

while (true)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.Write("\nEnter your prompt (or type 'exit' to quit): ");
    var userPrompt = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(userPrompt) || userPrompt.Trim().ToLower() == "exit")
        break;

    // Loader setup
    var loaderCts = new CancellationTokenSource();
    var loaderToken = loaderCts.Token;
    var loaderThread = new Thread(() =>
    {
        var loaderChars = new[] { '|', '/', '-', '\\' };
        int counter = 0;
        Console.Write("Waiting for AI response ");
        while (!loaderToken.IsCancellationRequested)
        {
            Console.Write(loaderChars[counter++ % loaderChars.Length]);
            Thread.Sleep(100);
            Console.Write('\b');
        }
        Console.WriteLine();
    });
    loaderThread.Start();

    // Await AI response
    var result = await orchestration.InvokeAsync(userPrompt, inProcessRuntime);
    var finalResult = await result.GetValueAsync();

    // Stop loader
    loaderCts.Cancel();
    loaderThread.Join();

    Console.ForegroundColor = ConsoleColor.White;
    foreach (var fresult in finalResult)
    {
        Console.WriteLine(fresult);
    }
}

await inProcessRuntime.RunUntilIdleAsync();

Console.ForegroundColor = ConsoleColor.Green;
Console.ForegroundColor = ConsoleColor.White;
Console.WriteLine("\nPress any key to exit...");
Console.Read();

#region [Tools]
static async Task<IList<McpClientTool>> GetEngagementToolsAsync(string hostUrl)
{
    var options = new SseClientTransportOptions { Endpoint = new Uri(hostUrl) };
    var transport = new SseClientTransport(options);
    var mcpClient = await McpClientFactory.CreateAsync(transport);
    return await mcpClient.ListToolsAsync().ConfigureAwait(false);
}
#endregion

#region [Agents]
static async Task<ChatCompletionAgent> CreateEngagementAgent(Kernel kernel)
{
    var engTools = await GetEngagementToolsAsync(ENGAGEMENT_MCP_HOSTURL);
    var agentKernel = kernel.Clone();
    agentKernel.Plugins.AddFromFunctions("engPlugin", engTools.Select(aiFunction => aiFunction.AsKernelFunction()));
    return new ChatCompletionAgent
    {
        Name = "EngagementAgent",
        Description = "Helps the auditor to work on the engagement process",
        Instructions = "You are an agent that calls engagement functions when prompted.",
        Kernel = agentKernel,
        Arguments = new KernelArguments(
            new OpenAIPromptExecutionSettings
            {
                FunctionChoiceBehavior = FunctionChoiceBehavior.Auto(options: new() { RetainArgumentTypes = true })
            })
    };
}

static async Task<ChatCompletionAgent> CreateTeamManagementAgent(Kernel kernel)
{
    var engTools = await GetEngagementToolsAsync(TEAM_MANAGEMENT_MCP_HOSTURL);
    var agentKernel = kernel.Clone();
    agentKernel.Plugins.AddFromFunctions("teamManagPlugin", engTools.Select(aiFunction => aiFunction.AsKernelFunction()));
    return new ChatCompletionAgent
    {
        Name = "TeamManagementAgent",
        Description = "Helps the admin to work on the team management process",
        Instructions = "You are an agent that calls team mangement functions when prompted.",
        Kernel = agentKernel,
        Arguments = new KernelArguments(
            new OpenAIPromptExecutionSettings
            {
                FunctionChoiceBehavior = FunctionChoiceBehavior.Auto(options: new() { RetainArgumentTypes = true })
            })
    };
}
#endregion

#pragma warning restore SKEXP0110
#pragma warning restore SKEXP0001
