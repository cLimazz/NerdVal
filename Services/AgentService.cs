
using System.Net.Http.Json;
using NerdVal.Web.Models;

namespace NerdVal.Web.Services;

public class AgentService
{
    private readonly HttpClient _httpClient;

    public AgentService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<Agent?> GetAgentAsync(string agentName)
    {
        return await _httpClient.GetFromJsonAsync<Agent>(
            $"Data/Agents/{agentName.ToLowerInvariant()}.json"
        );
    }

    public async Task<List<Agent>> GetAllAgentsAsync()
    {
        var agentNames = await _httpClient.GetFromJsonAsync<List<string>>(
            "Data/Agents/agents.json"
        );

        var agents = new List<Agent>();

        if (agentNames is null)
            return agents;

        foreach (var agentName in agentNames)
        {
            var agent = await GetAgentAsync(agentName);

            if (agent is not null)
                agents.Add(agent);
        }

        return agents;
    }
}
