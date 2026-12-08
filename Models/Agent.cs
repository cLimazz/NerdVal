
namespace NerdVal.Web.Models;

public class Agent
{
    public string Name { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public List<Ability> Abilities { get; set; } = new();
}
