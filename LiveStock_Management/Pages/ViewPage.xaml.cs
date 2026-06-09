namespace LiveStock_Management.Pages;

public partial class ViewPage : ContentPage
{
    Database db = new Database();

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
        var items = new List<object>();

        var cows = db.GetCows();
        foreach (var c in cows)
        {
            items.Add(new
            {
                Type = "Cow",
                Id = c.Id.ToString(),
                Expense = c.Expense.ToString(),
                Weight = c.Weight.ToString(),
                Colour = c.Colour,
                Milk = c.Milk.ToString(), 
                Wool = ""
            });
        }

        var sheep = db.GetSheep();
        foreach (var s in sheep)
        {
            items.Add(new
            {
                Type = "Sheep",
                Id = s.Id.ToString(),
                Expense = s.Expense.ToString(),
                Weight = s.Weight.ToString(),
                Colour = s.Colour,
                Milk = "",
                Wool = s.Wool.ToString()
            });
        }

        LivestockCollection.ItemsSource = items;
    }
}