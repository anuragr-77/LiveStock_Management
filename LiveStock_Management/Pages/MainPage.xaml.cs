using LiveStock_Management.Pages;

namespace LiveStock_Management.Pages;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void ViewClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ViewPage());
    }

    private async void AddClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AddPage());
    }

    private async void UpdateClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new UpdatePage());
    }

    private async void DeleteClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new DeletePage());
    }

    private async void StatsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new StatsPage());
    }

    private async void ForecastClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ForecastPage());
    }
}
