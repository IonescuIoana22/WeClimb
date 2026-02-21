using WeClimb.Views;

namespace WeClimb;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        // Pass required arguments to the LoginPage constructor
        MainPage = new AppShell();


    }
}