using LiveStock_Management.Models;

namespace LiveStock_Management.Pages;

public partial class StatsPage : ContentPage
{
    Database db = new Database();

    public StatsPage()
    {
        InitializeComponent();
    }

    private async void CalculateClicked(object sender, EventArgs e)
    {
        // Validate days
        if (!int.TryParse(DaysEntry.Text, out int days) || days <= 0)
        {
            await DisplayAlert("Error", "Please enter a valid number of days", "OK");
            return;
        }

        // Validate type picker
        if (TypePicker.SelectedItem is not string selectedType)
        {
            await DisplayAlert("Error", "Please select a livestock type", "OK");
            return;
        }

        // Validate colour picker
        if (ColourPicker.SelectedItem is not string selectedColour)
        {
            await DisplayAlert("Error", "Please select a livestock colour", "OK");
            return;
        }

        // Convert to lowercase to match existing logic
        string type = selectedType.ToLower();
        string colour = selectedColour.ToLower();

        // Get all records
        var cows = db.GetCows();
        var sheep = db.GetSheep();
        int totalOnFarm = cows.Count + sheep.Count;

        // Put them in a single list of Animal so we can use polymorphism
        List<Animal> selected = new List<Animal>();

        if (type == "all" || type == "cow")
        {
            foreach (var c in cows)
            {
                if (colour == "all" || c.Colour.ToLower() == colour)
                    selected.Add(c);
            }
        }

        if (type == "all" || type == "sheep")
        {
            foreach (var s in sheep)
            {
                if (colour == "all" || s.Colour.ToLower() == colour)
                    selected.Add(s);
            }
        }

        // For display
        string typeLabel = type == "all" ? "All" : (type == "cow" ? "Cow" : "Sheep");
        string colourLabel = colour == "all" ? "All" : (colour.Substring(0, 1).ToUpper() + colour.Substring(1));

        if (selected.Count == 0)
        {
            ResultLabel.Text = $"==Calculation Results==\nNumber of livestock ({typeLabel} type in {colourLabel} colour): 0";
            return;
        }

        // Do the calculations
        int count = selected.Count;
        int percent = (int)Math.Round((double)count / totalOnFarm * 100);

        double totalDailyTax = 0;
        double totalDailyProfit = 0;
        double totalWeight = 0;
        double totalDailyMilk = 0;
        double totalDailyWool = 0;

        foreach (var a in selected)
        {
            totalDailyTax += a.Weight * FarmInfo.Tax;
            totalDailyProfit += a.GetProfit();
            totalWeight += a.Weight;

            if (a is Cow c) totalDailyMilk += c.Milk;
            if (a is Sheep s) totalDailyWool += s.Wool;
        }

        double tax = totalDailyTax * days;
        double profit = totalDailyProfit * days;
        double avgWeight = totalWeight / count;
        double milk = totalDailyMilk * days;
        double wool = totalDailyWool * days;
        double produce = milk + wool;

        // Build the result text
        string result = "==Calculation Results==\n";
        result += $"Number of livestock ({typeLabel} type in {colourLabel} colour): {count}\n";
        result += $"Percentage of total livestock: {percent}%\n";
        result += $"Tax over {days} days: ${tax:F2}\n";
        result += $"Profit over {days} days: ${profit:F2}\n";
        result += $"Average weight of selected livestock: {avgWeight:F2}kg\n";
        result += $"Total produce over {days} days: {produce:F0}kg\n";

        if (totalDailyMilk > 0)
            result += $"- Milk (from Cows): {milk:F0}kg\n";

        if (totalDailyWool > 0)
            result += $"- Wool (from Sheep): {wool:F0}kg\n";

        // Daily Profit Breakdown — only when All / All
        if (type == "all" && colour == "all")
        {
            double cowProfit = 0;
            double sheepProfit = 0;
            int cowCount = 0;
            int sheepCount = 0;

            foreach (var a in selected)
            {
                if (a is Cow)
                {
                    cowProfit += a.GetProfit();
                    cowCount++;
                }
                else if (a is Sheep)
                {
                    sheepProfit += a.GetProfit();
                    sheepCount++;
                }
            }

            double avgCow = cowCount > 0 ? cowProfit / cowCount : 0;
            double avgSheep = sheepCount > 0 ? sheepProfit / sheepCount : 0;

            result += "--------------------------\n";
            result += $"Daily Profit Breakdown ({cowCount} cows, {sheepCount} sheep)\n";
            result += $"- Total daily cow profit: ${cowProfit:F2}\n";
            result += $"- Total daily sheep profit: ${sheepProfit:F2}\n";
            result += $"- Average daily cow profit: ${avgCow:F2}\n";
            result += $"- Average daily sheep profit: ${avgSheep:F2}\n";
        }

        ResultLabel.Text = result;
    }
}