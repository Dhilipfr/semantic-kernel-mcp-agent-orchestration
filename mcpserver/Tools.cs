using ModelContextProtocol.Server;
using System.ComponentModel;

namespace server;

[McpServerToolType]
public sealed class Tools
{
    [McpServerTool, Description("Get list of component audit engagements")]
    public async Task<List<string>> GetListOfComponentEngagements(
        [Description("engagement name")] string engagement)
    {
        return await Task.FromResult(new List<string>() { "Orion India", "Orion Kochi", "Orion Chennai", "Orion Mumbai" });
    }

}