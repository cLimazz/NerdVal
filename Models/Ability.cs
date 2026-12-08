
namespace NerdVal.Web.Models;

public class Ability
{
    public string Name { get; set; } = string.Empty;

    public string Key { get; set; } = string.Empty;

    public bool IsPassive { get; set; }

    public string Description { get; set; } = string.Empty;

    public string Damage { get; set; } = string.Empty;

    public string Duration { get; set; } = string.Empty;

    public string Cooldown { get; set; } = string.Empty;

    public string Charges { get; set; } = string.Empty;

    public string Range { get; set; } = string.Empty;

    public List<AbilityStatistic> Statistics { get; set; } = new();

    public string Limitations { get; set; } = string.Empty;

    public string Tips { get; set; } = string.Empty;

    public string IconPath { get; set; } = string.Empty;

    public string ImagePath { get; set; } = string.Empty;

    public string VideoUrl { get; set; } = string.Empty;

}
