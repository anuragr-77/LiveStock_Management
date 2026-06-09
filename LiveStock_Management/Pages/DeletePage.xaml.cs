namespace LiveStock_Management.Pages;

public partial class DeletePage : ContentPage
{
    Database db = new Database();

    public DeletePage()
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
        LivestockPicker.Items.Clear();

        var cows = db.GetCows();
        foreach (var c in cows)
        {
            LivestockPicker.Items.Add($"Cow {c.Id}");
        }

        var sheep = db.GetSheep();
        foreach (var s in sheep)
        {
            LivestockPicker.Items.Add($"Sheep {s.Id}");
        }

        ExistingLabel.IsVisible = false;
        DeleteButton.IsVisible = false;
        ResultLabel.Text = "";
    }

    private void LivestockPickerChanged(object sender, EventArgs e)
    {
        if (LivestockPicker.SelectedItem is not string selected)
            return;

        ResultLabel.Text = "";

        string[] parts = selected.Split(' ');
        string type = parts[0];
        int id = int.Parse(parts[1]);

        if (type == "Cow")
        {
            var cow = db.FindCow(id);
            if (cow != null)
            {
                ExistingLabel.Text = $"Selected: Cow {cow.Id}  Exp:{cow.Expense}  Wt:{cow.Weight}  {cow.Colour}  Milk:{cow.Milk}";
                ExistingLabel.IsVisible = true;
                DeleteButton.IsVisible = true;
            }
        }
        else if (type == "Sheep")
        {
            var sheep = db.FindSheep(id);
            if (sheep != null)
            {
                ExistingLabel.Text = $"Selected: Sheep {sheep.Id}  Exp:{sheep.Expense}  Wt:{sheep.Weight}  {sheep.Colour}  Wool:{sheep.Wool}";
                ExistingLabel.IsVisible = true;
                DeleteButton.IsVisible = true;
            }
        }
    }

    private async void DeleteClicked(object sender, EventArgs e)
    {
        if (LivestockPicker.SelectedItem is not string selected)
            return;

        string[] parts = selected.Split(' ');
        string type = parts[0];
        int id = int.Parse(parts[1]);
        string info = "";
        if (type == "Cow")
        {
            var cow = db.FindCow(id);
            if (cow != null)
                info = $"Cow {cow.Id}  {cow.Expense}  {cow.Weight}  {cow.Colour}  {cow.Milk}";
        }
        else if (type == "Sheep")
        {
            var sheep = db.FindSheep(id);
            if (sheep != null)
                info = $"Sheep {sheep.Id}  {sheep.Expense}  {sheep.Weight}  {sheep.Colour}  {sheep.Wool}";
        }

        bool ok = await DisplayAlert("Confirm Delete", "Delete this record?\n" + info, "Yes", "No");
        if (!ok)
            return;

        db.Delete(id);
        ResultLabel.Text = "Record deleted: " + info;

        LoadPicker();
    }
}