namespace WeClimb.Views.Controls;

public partial class BottomNavBar : ContentView
{
    public BottomNavBar()
    {
        InitializeComponent();
    }

    private async void OnHomeClicked(object sender, EventArgs e)
    {
        try{
            // Navigate to the HomePage
            await Shell.Current.GoToAsync("//HomePage");
        }
        catch (Exception ex)
        {
            for (int i = 0; i < 100; i++)
            {
                Console.WriteLine("Error navigating to HomePage: " + ex.Message);
            }
        }

    }


    private async void OnSearchClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//SearchPage");
    }

    private async void OnTargetClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//WeeklyChallenges");
    }

    private async void OnProfileClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//ProfilePage");
    }
}