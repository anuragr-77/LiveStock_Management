using LiveStock_Management.Models;

namespace LiveStock_Management.Pages;

public partial class UpdatePage : ContentPage
{
    Database db = new Database();
    Cow? foundCow = null;
    Sheep? foundSheep = null;

    public UpdatePage()
    {
        InitializeComponent();
    }

    private async void FindClicked(object sender, EventArgs e)
    {
        int id;
        if (!int.TryParse(IdEntry.Text, out id))
        {
            await DisplayAlert("Error", "Invalid input", "OK");
            return;
        }

        foundCow = db.FindCow(id);
        foundSheep = db.FindSheep(id);

        if (foundCow != null)
        {
            ExistingLabel.Text = $"Existing record to be updated: Cow {foundCow.Id}  {foundCow.Expense}  {foundCow.Weight}  {foundCow.Colour}  {foundCow.Milk}";
            EditForm.IsVisible = true;
        }
        else if (foundSheep != null)
        {
            ExistingLabel.Text = $"Existing record to be updated: Sheep {foundSheep.Id}  {foundSheep.Expense}  {foundSheep.Weight}  {foundSheep.Colour}  {foundSheep.Wool}";
            EditForm.IsVisible = true;
        }
        else
        {
            ExistingLabel.Text = "Non-existent livestock ID";
            EditForm.IsVisible = false;
        }
    }

    private async void UpdateClicked(object sender, EventArgs e)
    {
        if (foundCow != null)
        {
            // Update each field only if user typed something
            if (!string.IsNullOrWhiteSpace(ExpenseEntry.Text))
            {
                double v;
                if (!double.TryParse(ExpenseEntry.Text, out v))
                {
                    await DisplayAlert("Error", "Invalid input", "OK");
                    return;
                }
                foundCow.Expense = v;
            }

            if (!string.IsNullOrWhiteSpace(WeightEntry.Text))
            {
                double v;
                if (!double.TryParse(WeightEntry.Text, out v))
                {
                    await DisplayAlert("Error", "Invalid input", "OK");
                    return;
                }
                foundCow.Weight = v;
            }

            if (!string.IsNullOrWhiteSpace(ColourEntry.Text))
            {
                string c = ColourEntry.Text.Trim().ToLower();
                if (c != "black" && c != "red" && c != "white")
                {
                    await DisplayAlert("Error", "Invalid input", "OK");
                    return;
                }
                foundCow.Colour = c;
            }

            if (!string.IsNullOrWhiteSpace(ProduceEntry.Text))
            {
                double v;
                if (!double.TryParse(ProduceEntry.Text, out v))
                {
                    await DisplayAlert("Error", "Invalid input", "OK");
                    return;
                }
                foundCow.Milk = v;
            }

            db.UpdateCow(foundCow);
            ResultLabel.Text = $"Record updated: Cow {foundCow.Id}  {foundCow.Expense}  {foundCow.Weight}  {foundCow.Colour}  {foundCow.Milk}";
        }
        else if (foundSheep != null)
        {
            if (!string.IsNullOrWhiteSpace(ExpenseEntry.Text))
            {
                double v;
                if (!double.TryParse(ExpenseEntry.Text, out v))
                {
                    await DisplayAlert("Error", "Invalid input", "OK");
                    return;
                }
                foundSheep.Expense = v;
            }

            if (!string.IsNullOrWhiteSpace(WeightEntry.Text))
            {
                double v;
                if (!double.TryParse(WeightEntry.Text, out v))
                {
                    await DisplayAlert("Error", "Invalid input", "OK");
                    return;
                }
                foundSheep.Weight = v;
            }

            if (!string.IsNullOrWhiteSpace(ColourEntry.Text))
            {
                string c = ColourEntry.Text.Trim().ToLower();
                if (c != "black" && c != "red" && c != "white")
                {
                    await DisplayAlert("Error", "Invalid input", "OK");
                    return;
                }
                foundSheep.Colour = c;
            }

            if (!string.IsNullOrWhiteSpace(ProduceEntry.Text))
            {
                double v;
                if (!double.TryParse(ProduceEntry.Text, out v))
                {
                    await DisplayAlert("Error", "Invalid input", "OK");
                    return;
                }
                foundSheep.Wool = v;
            }

            db.UpdateSheep(foundSheep);
            ResultLabel.Text = $"Record updated: Sheep {foundSheep.Id}  {foundSheep.Expense}  {foundSheep.Weight}  {foundSheep.Colour}  {foundSheep.Wool}";
        }
    }
}