using LiveStock_Management.Models;
using SQLite;

namespace LiveStock_Management.Models;

[Table("Cow")]
public class Cow : Animal
{
    public double Milk { get; set; }

    // Cow income = milk * milk price
    public override double CalculateIncome()
    {
        return Milk * FarmInfo.MilkPrice;
    }
}
