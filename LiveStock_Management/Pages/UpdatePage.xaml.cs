using LiveStock_Management.Models;

namespace LiveStock_Management.Pages;

public partial class UpdatePage : ContentPage
{
    Database db = new Database();
    Cow? foundCow = null;
    Sheep? foundSheep = null;

    List<string> pickerItems = new List<string>();

    public UpdatePage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadPicker();
    }

    private void LoadPicker()
    {
        pickerItems.Clear();
        LivestockPicker.Items.Clear();

        var cows = db.GetCows();
        foreach (var c in cows)
        {
            string item = $"Cow  {c.Id}";
            pickerItems.Add(item);
            LivestockPicker.Items.Add(item);
        }
        var sheep = db.GetSheep();
        foreach (var s in sheep)
        {
            string item = $"Sheep  {s.Id}";
            pickerItems.Add(item);
            LivestockPicker.Items.Add(item);
        }
        EditForm.IsVisible = false;
        ExistingLabel.IsVisible = false;
        ResultLabel.Text = "";
        foundCow = null;
        foundSheep = null;
    }

    private void LivestockPickerChanged(object sender, EventArgs e)
    {
        if (LivestockPicker.SelectedItem is not string selected)
            return;

        foundCow = null;
        foundSheep = null;
        ResultLabel.Text = "";

        if (selected.StartsWith("Cow"))
        {
            string[] parts = selected.Split("  ");
            if (int.TryParse(parts[1].Trim(), out int id))
            {
                foundCow = db.FindCow(id);
            }

            if (foundCow != null)
            {
                ExistingLabel.Text = $"Selected: Cow {foundCow.Id}  {foundCow.Expense}  {foundCow.Weight}  {foundCow.Colour}  Milk:{foundCow.Milk}";
                ExistingLabel.IsVisible = true;

                ExpenseEntry.Text = foundCow.Expense.ToString();
                WeightEntry.Text = foundCow.Weight.ToString();
                ColourPicker.SelectedItem = char.ToUpper(foundCow.Colour[0]) + foundCow.Colour.Substring(1);

                // Show milk, hide wool
                MilkLabel.IsVisible = true;
                MilkEntry.IsVisible = true;
                MilkEntry.Text = foundCow.Milk.ToString();
                WoolLabel.IsVisible = false;
                WoolEntry.IsVisible = false;
                WoolEntry.Text = "";

                EditForm.IsVisible = true;
            }
        }
        else if (selected.StartsWith("Sheep"))
        {
            string[] parts = selected.Split("  ");
            if (int.TryParse(parts[1].Trim(), out int id))
            {
                foundSheep = db.FindSheep(id);
            }

            if (foundSheep != null)
            {
                ExistingLabel.Text = $"Selected: Sheep {foundSheep.Id}  {foundSheep.Expense}  {foundSheep.Weight}  {foundSheep.Colour}  Wool:{foundSheep.Wool}";
                ExistingLabel.IsVisible = true;

                ExpenseEntry.Text = foundSheep.Expense.ToString();
                WeightEntry.Text = foundSheep.Weight.ToString();
                ColourPicker.SelectedItem = char.ToUpper(foundSheep.Colour[0]) + foundSheep.Colour.Substring(1);
                WoolLabel.IsVisible = true;
                WoolEntry.IsVisible = true;
                WoolEntry.Text = foundSheep.Wool.ToString();
                MilkLabel.IsVisible = false;
                MilkEntry.IsVisible = false;
                MilkEntry.Text = "";

                EditForm.IsVisible = true;
            }
        }
    }

    private async void UpdateClicked(object sender, EventArgs e)
    {
        if (foundCow != null)
        {
            // Validate and update expense
            if (!double.TryParse(ExpenseEntry.Text, out double expense) || expense <= 0)
            {
                await DisplayAlert("Error", "Please enter a valid expense value", "OK");
                return;
            }

            // Validate and update weight
            if (!double.TryParse(WeightEntry.Text, out double weight) || weight <= 0)
            {
                await DisplayAlert("Error", "Please enter a valid weight value", "OK");
                return;
            }

            // Validate colour
            if (ColourPicker.SelectedItem is not string colour)
            {
                await DisplayAlert("Error", "Please select a colour", "OK");
                return;
            }

            // Validate milk
            if (!double.TryParse(MilkEntry.Text, out double milk) || milk <= 0)
            {
                await DisplayAlert("Error", "Please enter a valid milk value", "OK");
                return;
            }

            foundCow.Expense = expense;
            foundCow.Weight = weight;
            foundCow.Colour = colour.ToLower();
            foundCow.Milk = milk;

            db.UpdateCow(foundCow);
            ResultLabel.Text = $"Record updated: Cow {foundCow.Id}  {foundCow.Expense}  {foundCow.Weight}  {foundCow.Colour}  {foundCow.Milk}";
        }
        else if (foundSheep != null)
        {
            // Validate and update expense
            if (!double.TryParse(ExpenseEntry.Text, out double expense) || expense <= 0)
            {
                await DisplayAlert("Error", "Please enter a valid expense value", "OK");
                return;
            }

            // Validate and update weight
            if (!double.TryParse(WeightEntry.Text, out double weight) || weight <= 0)
            {
                await DisplayAlert("Error", "Please enter a valid weight value", "OK");
                return;
            }

            // Validate colour
            if (ColourPicker.SelectedItem is not string colour)
            {
                await DisplayAlert("Error", "Please select a colour", "OK");
                return;
            }

            // Validate wool
            if (!double.TryParse(WoolEntry.Text, out double wool) || wool <= 0)
            {
                await DisplayAlert("Error", "Please enter a valid wool value", "OK");
                return;
            }

            foundSheep.Expense = expense;
            foundSheep.Weight = weight;
            foundSheep.Colour = colour.ToLower();
            foundSheep.Wool = wool;

            db.UpdateSheep(foundSheep);
            ResultLabel.Text = $"Record updated: Sheep {foundSheep.Id}  {foundSheep.Expense}  {foundSheep.Weight}  {foundSheep.Colour}  {foundSheep.Wool}";
        }

        LoadPicker();
    }
}