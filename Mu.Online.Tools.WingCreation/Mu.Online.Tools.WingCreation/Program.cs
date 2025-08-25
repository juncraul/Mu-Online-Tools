// See https://aka.ms/new-console-template for more information

using System.Text.Json;
using Mu.Online.Tools.WingCreation.Models;

var json = File.ReadAllText("recipes.json");

// Deserialize into a list of ChaosRecipe
var options = new JsonSerializerOptions
{
    PropertyNameCaseInsensitive = true
};

var recipes = JsonSerializer.Deserialize<List<ItemRecipe>>(json, options);
var random = new Random();

OutputDatabase();
var inventories = new List<(Inventory, bool)>();
for (var i = 0; i < 1000; i++)
{
    var (inventory, result) = CraftWingLevel1();
    inventories.Add((inventory, result));
}

PrintStatistics(inventories);

return;

(Inventory, bool) CraftWingLevel1()
{
    var inventory = new Inventory();

    var chaosWeapon = CraftChaosWeapon(inventory);
    Console.WriteLine(chaosWeapon == null ? "Failed to craft Chaos Weapon." : $"Crafted: {chaosWeapon}");

    if (chaosWeapon == null)
        return (inventory, false);

    //Each lower magic stone adds +5% success rate
    var willTryWithXLowerMagicStones = random.Next(0, 11);
    var lowerMagicStoneSoFar = 0;
    while (lowerMagicStoneSoFar < willTryWithXLowerMagicStones)
    {
        var lowerMagicStone = CraftLowerMagicStone(inventory);
        if (lowerMagicStone == null)
        {
            Console.WriteLine("Failed to craft Lower Magic Stone.");
            continue;
        }

        lowerMagicStoneSoFar++;
        Console.WriteLine($"Crafted: {lowerMagicStone} (Total so far: {lowerMagicStoneSoFar})");
    }

    var wingSuccessRate = 45 + willTryWithXLowerMagicStones * 5;
    Console.WriteLine($"Final Wing Level 1 success rate: {wingSuccessRate}%");

    var wingCreated = random.Next(100) < wingSuccessRate;
    Console.WriteLine(wingCreated ? "Successfully created Wing Level 1!" : "Failed to create Wing Level 1.");
    Console.WriteLine(inventory.PrintResult());
    Console.WriteLine("-------------------------");
    return (inventory, wingCreated);
}

object? CraftLowerMagicStone(Inventory inventory)
{
    // Buy +3 item and upgrade to +6/+4
    var baseItemPlus = 3;
    var option = 4;

    while (baseItemPlus < 6)
    {
        if (random.Next(100) < 50)
        {
            inventory.JewelOfSoulUsed++;
            baseItemPlus = UpgradeItemWithSoul(baseItemPlus);
        }
        else
        {
            inventory.JewelOfBlessUsed++;
            baseItemPlus = UpgradeItemWithBless(baseItemPlus);
        }

        if (baseItemPlus <= 2) // item broke too far
        {
            return null;
        }
    }

    // Upgrade option to +4 using Jewel of Life
    while (option < 4)
    {
        option = UpgradeItemWithLife(option, 0);
        inventory.JewelOfLifeUsed++;
    }

    // Chaos Machine combine
    // (officially 100% success, so we don’t really need RNG here)
    inventory.JewelOfChaosUsed++;
    var success = TryToUpgrade(100); // always true

    if (!success) return null;

    return "Lower Magic Stone";
}

object? CraftChaosWeapon(Inventory inventory)
{
    // Buy +3 item and upgrade to +4/+4
    var baseItemPlus = 3;
    var option = 4;

    while (baseItemPlus < 4)
    {
        if (random.Next(100) < 50)
        {
            inventory.JewelOfSoulUsed++;
            baseItemPlus = UpgradeItemWithSoul(baseItemPlus);
        }
        else
        {
            inventory.JewelOfBlessUsed++;
            baseItemPlus = UpgradeItemWithBless(baseItemPlus);
        }

        if (baseItemPlus == 2)
        {
            return null;
        }
    }

    while (option < 4)
    {
        option = UpgradeItemWithLife(0, 0);
        inventory.JewelOfLifeUsed++;
    }

    // Now we try Chaos Weapon combine
    inventory.JewelOfChaosUsed++;
    var success = TryToUpgrade(100); // 100% base success rate

    if (!success) return null;

    string[] chaosWeapons = ["Chaos Dragon Axe", "Chaos Nature Bow", "Chaos Lightning Staff"];
    return chaosWeapons[random.Next(chaosWeapons.Length)];
}

int UpgradeItemWithSoul(int plus, int extraChance = 0)
{
    var chance = 50 + extraChance;
    return TryToUpgrade(chance) ? plus + 1 : (plus == 0 ? 0 : plus - 1);
}

int UpgradeItemWithBless(int plus, int extraChance = 0)
{
    var chance = 100 + extraChance;
    return TryToUpgrade(chance) ? plus + 1 : (plus == 0 ? 0 : plus - 1);
}
int UpgradeItemWithLife(int plus, int extraChance = 0)
{
    var chance = 50 + extraChance;
    return TryToUpgrade(chance) ? plus + 4 : (plus == 0 ? 0 : plus - 4);
}

bool TryToUpgrade(int chance)
{
    return random.Next(100) < chance;
}

void OutputDatabase()
{
    if (recipes == null)
    {
        return;
    }

    foreach (var recipe in recipes)
    {
        Console.WriteLine($"--- {recipe.Name} ---");
        Console.WriteLine("Reagents:");
        foreach (var r in recipe.Reagents)
        {
            Console.WriteLine($" - {r.Quantity}x {r.ItemName} (Min Lv:{r.MinimumLevel}, Opt:{r.MinimumOption})");
        }

        Console.WriteLine("Possible Outcomes: " + string.Join(", ", recipe.PossibleOutcomes));
        Console.WriteLine($"Base Success Rate: {recipe.BaseSuccessRate}%");
        Console.WriteLine($"Zen Cost Formula: {recipe.ZenCostFormula}");
        Console.WriteLine();
    }
}

void PrintStatistics(List<(Inventory inventory, bool success)> list)
{
    // Calculate totals
    int totalChaos = list.Select(a => a.inventory).Sum(inv => inv.JewelOfChaosUsed);
    int totalBless = list.Select(a => a.inventory).Sum(inv => inv.JewelOfBlessUsed);
    int totalSoul = list.Select(a => a.inventory).Sum(inv => inv.JewelOfSoulUsed);
    int totalLife = list.Select(a => a.inventory).Sum(inv => inv.JewelOfLifeUsed);

    int totalSuccessChaos = list.Where(a => a.success).Select(a => a.inventory).Sum(inv => inv.JewelOfChaosUsed);
    int totalSuccessBless = list.Where(a => a.success).Select(a => a.inventory).Sum(inv => inv.JewelOfBlessUsed);
    int totalSuccessSoul = list.Where(a => a.success).Select(a => a.inventory).Sum(inv => inv.JewelOfSoulUsed);
    int totalSuccessLife = list.Where(a => a.success).Select(a => a.inventory).Sum(inv => inv.JewelOfLifeUsed);

    // Calculate averages
    double avgChaos = list.Select(a => a.inventory).Average(inv => inv.JewelOfChaosUsed);
    double avgBless = list.Select(a => a.inventory).Average(inv => inv.JewelOfBlessUsed);
    double avgSoul = list.Select(a => a.inventory).Average(inv => inv.JewelOfSoulUsed);
    double avgLife = list.Select(a => a.inventory).Average(inv => inv.JewelOfLifeUsed);

    // Calculate averages
    double avgSuccessChaos = list.Where(a => a.success).Select(a => a.inventory).Average(inv => inv.JewelOfChaosUsed);
    double avgSuccessBless = list.Where(a => a.success).Select(a => a.inventory).Average(inv => inv.JewelOfBlessUsed);
    double avgSuccessSoul = list.Where(a => a.success).Select(a => a.inventory).Average(inv => inv.JewelOfSoulUsed);
    double avgSuccessLife = list.Where(a => a.success).Select(a => a.inventory).Average(inv => inv.JewelOfLifeUsed);

    // Output statistics
    Console.WriteLine("=== Statistics ===");
    Console.WriteLine($"Total Jewel of Chaos used: {totalChaos}, Average: {avgChaos:F2}, Average Success: {avgSuccessChaos:F2}");
    Console.WriteLine($"Total Jewel of Bless used: {totalBless}, Average: {avgBless:F2}, Average Success: {avgSuccessBless:F2}");
    Console.WriteLine($"Total Jewel of Soul used : {totalSoul},  Average: {avgSoul:F2},  Average Success: {avgSuccessSoul:F2}");
    Console.WriteLine($"Total Jewel of Life used : {totalLife},  Average: {avgLife:F2},  Average Success: {avgSuccessLife:F2}");

    Console.WriteLine($"Total Success: {list.Count(a => a.success)}");
    Console.WriteLine($"Total Cost in Bless: {list.Sum(a => a.inventory.TotalInBless)}");
    Console.WriteLine($"Total Cost in Bless (On Success): {list.Where(a => a.success).Sum(a => a.inventory.TotalInBless)}");

    var cheapestInventory = list.Where(a => a.success).Select(a => a.inventory).MinBy(a => a.TotalInBless);
    Console.WriteLine($"Cheapest: {cheapestInventory?.TotalInBless} Bless");
    Console.WriteLine(cheapestInventory?.PrintResult());
}