using SQLite;

namespace LiveStock_Management.Models;

[Table("Sheep")]
public class Sheep : Animal
{
    public double Wool { get; set; }

    // Sheep income = wool * wool price
    public override double CalculateIncome()
    {
        return Wool * FarmInfo.WoolPrice;
    }
}
