using System.Text;

namespace Mu.Online.Tools.WingCreation.Models;

internal class Inventory
{
    public int JewelOfChaosUsed;
    public int JewelOfBlessUsed;
    public int JewelOfSoulUsed;
    public int JewelOfLifeUsed;
    public float TotalInBless => JewelOfBlessUsed * 1 + JewelOfSoulUsed / 4f + JewelOfLifeUsed / 16f + JewelOfChaosUsed / 10f;

    public string PrintResult()
    {
        var sb = new StringBuilder();

        if (JewelOfChaosUsed > 0)
            sb.AppendLine($"Jewel of Chaos used: {JewelOfChaosUsed}");

        if (JewelOfBlessUsed > 0)
            sb.AppendLine($"Jewel of Bless used: {JewelOfBlessUsed}");

        if (JewelOfSoulUsed > 0)
            sb.AppendLine($"Jewel of Soul used: {JewelOfSoulUsed}");

        if (JewelOfLifeUsed > 0)
            sb.AppendLine($"Jewel of Life used: {JewelOfLifeUsed}");

        return sb.ToString().TrimEnd();
    }
}