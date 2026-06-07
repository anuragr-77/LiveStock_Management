namespace LiveStock_Management.Pages;

public partial class ViewPage : ContentPage
{
    Database db = new Database();

    public ViewPage()
    {
        InitializeComponent();
        LoadList();
    }

    // Reload list every time the page is shown (in case records were added/edited)
    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadList();
    }

    private void LoadList()
    {
        string text = "";

        // Get cows
        var cows = db.GetCows();
        foreach (var c in cows)
        {
            text += $"Cow\t{c.Id}\t{c.Expense}\t{c.Weight}\t{c.Colour}\t{c.Milk}\n";
        }

        // Get sheep
        var sheep = db.GetSheep();
        foreach (var s in sheep)
        {
            text += $"Sheep\t{s.Id}\t{s.Expense}\t{s.Weight}\t{s.Colour}\t\t{s.Wool}\n";
        }

        // ListLabel should be defined as a Label in your XAML and accessed here as a Label, not object
        ListLabel.Text = text;
    }
}