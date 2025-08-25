namespace Mu.Online.Tools.WingCreation.Models;

public class Reagent
{
    public string ItemName { get; set; } = string.Empty;
    public int MinimumLevel { get; set; } = 0;   // e.g. +4
    public int MinimumOption { get; set; } = 0;  // e.g. +4 option
    public int Quantity { get; set; } = 1;
    public bool IsOptional { get; set; } = false; // e.g. Bless/Soul to boost chance
}