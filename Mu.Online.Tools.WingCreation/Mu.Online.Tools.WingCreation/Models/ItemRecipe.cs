namespace Mu.Online.Tools.WingCreation.Models;

public class ItemRecipe
{
    public string Name { get; set; } = string.Empty;
    public List<Reagent> Reagents { get; set; } = [];
    public List<string> PossibleOutcomes { get; set; } = [];
    public double BaseSuccessRate { get; set; } // In percentage
    public string ZenCostFormula { get; set; } = string.Empty; // e.g. "SuccessRate * 10000"
    public int MinQuantity = 1;
    public int MaxQuantity = 1;
}