using LiveStock_Management.Models;

namespace LiveStock_Management.Pages;

public partial class ViewPage : ContentPage
{
    Database db = new Database();

    List<LivestockRow> allItems = new List<LivestockRow>();

    public ViewPage()
    {
        InitializeComponent();
        LoadList();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadList();
    }

    private void LoadList()
    {
        allItems.Clear();

        // Load cows
        var cows = db.GetCows();
        foreach (var c in cows)
        {
            double cost = c.Expense + (c.Weight * FarmInfo.Tax);

            // Income = milk * milk price
            double income = c.Milk * FarmInfo.MilkPrice;

            // Profit = income - cost
            double profit = income - cost;

            allItems.Add(new LivestockRow
            {
                Type = "Cow",
                Id = c.Id.ToString(),
                Expense = c.Expense.ToString(),
                Weight = c.Weight,
                Colour = c.Colour,
                Milk = c.Milk.ToString(),
                Wool = "",
                Cost = cost,
                Profit = profit
            });
        }

        // Load sheep
        var sheep = db.GetSheep();
        foreach (var s in sheep)
        {
            double cost = s.Expense + (s.Weight * FarmInfo.Tax);
            double income = s.Wool * FarmInfo.WoolPrice;
            double profit = income - cost;

            allItems.Add(new LivestockRow
            {
                Type = "Sheep",
                Id = s.Id.ToString(),
                Expense = s.Expense.ToString(),
                Weight = s.Weight,
                Colour = s.Colour,
                Milk = "",
                Wool = s.Wool.ToString(),
                Cost = cost,
                Profit = profit
            });
        }

        ApplySort();
    }

    // Called when sort picker changes
    private void SortPickerChanged(object sender, EventArgs e)
    {
        ApplySort();
    }

    private void ApplySort()
    {
        List<LivestockRow> sorted;

        string selected = SortPicker.SelectedItem as string ?? "Default";

        switch (selected)
        {
            case "Weight (Descending)":
                sorted = allItems.OrderByDescending(x => x.Weight).ToList();
                break;

            case "Colour (Descending)":
                sorted = allItems.OrderByDescending(x => x.Colour).ToList();
                break;

            case "Cost (Descending)":
                sorted = allItems.OrderByDescending(x => x.Cost).ToList();
                break;

            case "Profit (Descending)":
                sorted = allItems.OrderByDescending(x => x.Profit).ToList();
                break;

            default:
                sorted = allItems.ToList();
                break;
        }

        LivestockCollection.ItemsSource = sorted;
    }
}
public class LivestockRow
{
    public string Type { get; set; } = "";
    public string Id { get; set; } = "";
    public string Expense { get; set; } = "";
    public double Weight { get; set; }
    public string Colour { get; set; } = "";
    public string Milk { get; set; } = "";
    public string Wool { get; set; } = "";
    public double Cost { get; set; }
    public double Profit { get; set; }
}