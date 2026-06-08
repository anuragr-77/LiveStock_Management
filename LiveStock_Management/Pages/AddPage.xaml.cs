using LiveStock_Management.Models;

namespace LiveStock_Management.Pages;

public partial class AddPage : ContentPage
{
    Database db = new Database();

    public AddPage()
    {
        InitializeComponent();
    }

    private async void AddClicked(object sender, EventArgs e)
    {
        // Check type
        string type = (TypeEntry.Text ?? "").Trim().ToLower();
        if (type != "cow" && type != "sheep")
        {
            await DisplayAlert("Error", "Invalid livestock type", "OK");
            return;
        }

        // Check expense is a number
        double expense;
        if (!double.TryParse(ExpenseEntry.Text, out expense))
        {
            await DisplayAlert("Error", "Invalid input", "OK");
            return;
        }

        // Check weight is a number
        double weight;
        if (!double.TryParse(WeightEntry.Text, out weight))
        {
            await DisplayAlert("Error", "Invalid input", "OK");
            return;
        }

        // Check colour
        string colour = (ColourEntry.Text ?? "").Trim().ToLower();
        if (colour != "black" && colour != "red" && colour != "white")
        {
            await DisplayAlert("Error", "Invalid input", "OK");
            return;
        }

        // Check milk/wool is a number
        double produce;
        if (!double.TryParse(ProduceEntry.Text, out produce))
        {
            await DisplayAlert("Error", "Invalid input", "OK");
            return;
        }

        // Add the record
        if (type == "cow")
        {
            Cow c = new Cow();
            c.Expense = expense;
            c.Weight = weight;
            c.Colour = colour;
            c.Milk = produce;
            db.AddCow(c);
            ResultLabel.Text = $"Record added: Cow {c.Id}  {expense}  {weight}  {colour}  {produce}";
        }
        else
        {
            Sheep s = new Sheep();
            s.Expense = expense;
            s.Weight = weight;
            s.Colour = colour;
            s.Wool = produce;
            db.AddSheep(s);
            ResultLabel.Text = $"Record added: Sheep {s.Id}  {expense}  {weight}  {colour}  {produce}";
        }

        // Clear the form
        TypeEntry.Text = "";
        ExpenseEntry.Text = "";
        WeightEntry.Text = "";
        ColourEntry.Text = "";
        ProduceEntry.Text = "";
    }
}
