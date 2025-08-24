using ModelContextProtocol.Server;
using System.ComponentModel;

namespace TeamManagementMCP
{
    [McpServerToolType]
    public class ManagementTools
    {
        [McpServerTool, Description("Get list of team management users")]
        public async Task<List<string>> GetListOfUsers(
            [Description("engagement name")] string engagement)
        {
            return await Task.FromResult(new List<string>() { "Dhilip", "Faizan", "Rahul", "Deepak", "Aravindan", "Vivek", "Shravan", "Kalaivani" });
        }
    }
}
