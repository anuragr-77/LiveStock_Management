using LiveStock_Management.Models;

namespace LiveStock_Management.Pages;

public partial class AddPage : ContentPage
{
    Database db = new Database();

    public AddPage()
    {
        InitializeComponent();
    }

    // Show Milk or Wool field depending on selected type
    private void TypePickerChanged(object sender, EventArgs e)
    {
        if (TypePicker.SelectedItem is not string type)
            return;

        MilkLabel.IsVisible = type == "Cow";
        MilkEntry.IsVisible = type == "Cow";
        WoolLabel.IsVisible = type == "Sheep";
        WoolEntry.IsVisible = type == "Sheep";
    }

    private async void AddClicked(object sender, EventArgs e)
    {
        // Validate type selection
        if (TypePicker.SelectedItem is not string type)
        {
            await DisplayAlert("Error", "Please select a livestock type", "OK");
            return;
        }

        // Validate expense
        if (!double.TryParse(ExpenseEntry.Text, out double expense) || expense <= 0)
        {
            await DisplayAlert("Error", "Please enter a valid expense value", "OK");
            return;
        }

        // Validate weight
        if (!double.TryParse(WeightEntry.Text, out double weight) || weight <= 0)
        {
            await DisplayAlert("Error", "Please enter a valid weight value", "OK");
            return;
        }

        // Validate colour selection
        if (ColourPicker.SelectedItem is not string colour)
        {
            await DisplayAlert("Error", "Please select a colour", "OK");
            return;
        }

        if (type == "Cow")
        {
            // Validate milk
            if (!double.TryParse(MilkEntry.Text, out double milk) || milk <= 0)
            {
                await DisplayAlert("Error", "Please enter a valid milk value", "OK");
                return;
            }

            Cow c = new Cow
            {
                Expense = expense,
                Weight = weight,
                Colour = colour.ToLower(),
                Milk = milk
            };
            db.AddCow(c);
            ResultLabel.Text = $"Record added: Cow {c.Id}  {expense}  {weight}  {colour}  {milk}";
        }
        else
        {
            // Validate wool
            if (!double.TryParse(WoolEntry.Text, out double wool) || wool <= 0)
            {
                await DisplayAlert("Error", "Please enter a valid wool value", "OK");
                return;
            }

            Sheep s = new Sheep
            {
                Expense = expense,
                Weight = weight,
                Colour = colour.ToLower(),
                Wool = wool
            };
            db.AddSheep(s);
            ResultLabel.Text = $"Record added: Sheep {s.Id}  {expense}  {weight}  {colour}  {wool}";
        }

        TypePicker.SelectedItem = null;
        ColourPicker.SelectedItem = null;
        ExpenseEntry.Text = "";
        WeightEntry.Text = "";
        MilkEntry.Text = "";
        WoolEntry.Text = "";

        MilkLabel.IsVisible = false;
        MilkEntry.IsVisible = false;
        WoolLabel.IsVisible = false;
        WoolEntry.IsVisible = false;
    }
}