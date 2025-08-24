using AzureAI.Community.SK.Connector.GitHub.Models.OpenAI;
using Microsoft.SemanticKernel;

namespace AgentOrchestrationUsingSemanticKernel
{
    public static class KernelBuilder
    {
        public static Kernel Create()
        {
            //Create a kernel builder and add the Azure OpenAI Chat Completion service
            var builder = Kernel.CreateBuilder()
                .AddGitHubOpenAIChatCompletion(Config.ModelName, Config.Endpoint, Config.GitHubToken);

            return builder.Build()!;
        }
    }
    public static class Config
    {
        /// <summary>
        /// GitHub AI Model Name
        /// </summary>
        public static string ModelName => "openai/gpt-4o-mini";

        /// <summary>
        ///GitHub AI Endpoint
        /// </summary>
        public static string Endpoint => "https://models.github.ai/inference";

        /// <summary>
        /// GitHub Token
        /// </summary>
        public static string GitHubToken => Environment.GetEnvironmentVariable("GITHUB_TOKEN") ?? "";

    }
}
