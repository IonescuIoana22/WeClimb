using WeClimb.Views;

namespace WeClimb;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        // ProfilePage = new Views.ProfilePage();
        // Routing.RegisterRoute(nameof(ProfilePage), typeof(ProfilePage));
        Routing.RegisterRoute("profile", typeof(ProfilePage));
        // Routing.RegisterRoute(nameof(HomePage), typeof(HomePage));
    }
}