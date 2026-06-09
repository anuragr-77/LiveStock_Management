using LiveStock_Management.Models;

namespace LiveStock_Management.Pages;

public partial class ForecastPage : ContentPage
{
    Database db = new Database();

    public ForecastPage()
    {
        InitializeComponent();
    }

    private async void ForecastClicked(object sender, EventArgs e)
    {
        // Validate type selection
        if (TypePicker.SelectedItem is not string selectedType)
        {
            await DisplayAlert("Error", "Please select a livestock type", "OK");
            return;
        }

        // Convert to lowercase to match existing logic
        string type = selectedType.ToLower();

        // Check quantity
        if (!int.TryParse(QtyEntry.Text, out int qty) || qty <= 0)
        {
            await DisplayAlert("Error", "Please enter investment quantity.", "OK");
            return;
        }

        // Check days
        if (!int.TryParse(DaysEntry.Text, out int days) || days <= 0)
        {
            await DisplayAlert("Error", "Please enter a valid number of days (greater than 0).", "OK");
            return;
        }

        string result = "==Calculation Results==\n";

        if (type == "cow")
        {
            var cows = db.GetCows();
            if (cows.Count == 0)
            {
                await DisplayAlert("Error", "No cows on the farm yet.", "OK");
                return;
            }
            double total = 0;
            foreach (var c in cows)
                total += c.GetProfit();
            double avg = total / cows.Count;
            double estProfit = avg * qty * days;
            result += $"Based on Avg Daily Cow Profit of ${avg:F2}\n";
            result += $"Buying {qty} cows would bring in estimated profit over {days} days: ${estProfit:F0}";
        }
        else
        {
            var sheep = db.GetSheep();
            if (sheep.Count == 0)
            {
                await DisplayAlert("Error", "No sheep on the farm yet.", "OK");
                return;
            }
            double total = 0;
            foreach (var s in sheep)
                total += s.GetProfit();
            double avg = total / sheep.Count;
            double estProfit = avg * qty * days;
            result += $"Based on Avg Daily Sheep Profit of ${avg:F2}\n";
            result += $"Buying {qty} sheep would bring in estimated profit over {days} days: ${estProfit:F0}";
        }

        ResultLabel.Text = result;
    }
}