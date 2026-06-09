namespace LiveStock_Management.Pages;

public partial class DeletePage : ContentPage
{
    Database db = new Database();

    public DeletePage()
    {
        InitializeComponent();
    }

    private async void DeleteClicked(object sender, EventArgs e)
    {
        int id;
        if (!int.TryParse(IdEntry.Text, out id))
        {
            await DisplayAlert("Error", "Invalid input", "OK");
            return;
        }

        // Look up the record first to check if it exists
        var cow = db.FindCow(id);
        var sheep = db.FindSheep(id);

        if (cow == null && sheep == null)
        {
            await DisplayAlert("Error", "Non-existent livestock ID", "OK");
            return;
        }

        // Build a message of the record so the user can see what they are deleting
        string info = "";
        if (cow != null)
            info = $"Cow {cow.Id}  {cow.Expense}  {cow.Weight}  {cow.Colour}  {cow.Milk}";
        else if (sheep != null)
            info = $"Sheep {sheep.Id}  {sheep.Expense}  {sheep.Weight}  {sheep.Colour}  {sheep.Wool}";

        // Ask for confirmation before deleting
        bool ok = await DisplayAlert("Confirm", "Delete this record?\n" + info, "Yes", "No");
        if (!ok)
            return;

        db.Delete(id);
        ResultLabel.Text = "Record deleted: " + info;
        IdEntry.Text = "";
    }
}
