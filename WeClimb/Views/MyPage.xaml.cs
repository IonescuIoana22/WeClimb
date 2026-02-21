namespace WeClimb.Views;

public partial class MyPage : ContentPage
{
    public MyPage()
    {
        InitializeComponent();
    }

    private async void OnEditProfileTapped(object sender, TappedEventArgs e)
    {
        EditProfileGrid.BackgroundColor = Colors.LightGray;
        await Task.Delay(120);
        EditProfileGrid.BackgroundColor = Colors.White;
        Console.WriteLine("Hello, World!1");
    }

    private async void OnViewStatsTapped(object sender, TappedEventArgs e)
    {
        try
        {
            ViewStatsGrid.BackgroundColor = Colors.LightGray;
            await Task.Delay(120);
            ViewStatsGrid.BackgroundColor = Colors.White;

            Routing.RegisterRoute("profile", typeof(ProfilePage));

            Console.WriteLine("Hello, World!2");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in OnViewStatsTapped: {ex.Message}");
        }
    }

    private async void OnSettingsTapped(object sender, TappedEventArgs e)
    {
        SettingsGrid.BackgroundColor = Colors.LightGray;
        await Task.Delay(120);
        SettingsGrid.BackgroundColor = Colors.White;
        Console.WriteLine("Hello, World!3");
    }
}