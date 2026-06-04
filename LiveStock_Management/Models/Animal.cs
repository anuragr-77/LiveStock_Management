using LiveStock_Management.Models;
using SQLite;

namespace LiveStock_Management.Models;

// Abstract base class. Cow and Sheep both inherit from this.
public abstract class Animal
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public double Expense { get; set; }
    public double Weight { get; set; }
    public string Colour { get; set; } = "";

    // Each subclass works out its own income (milk for cow, wool for sheep)
    public abstract double CalculateIncome();

    // Cost = expense + tax (tax is weight * tax per kg)
    public double GetCost()
    {
        return Expense + (Weight * FarmInfo.Tax);
    }

    // Profit = income - cost
    public double GetProfit()
    {
        return CalculateIncome() - GetCost();
    }
}
