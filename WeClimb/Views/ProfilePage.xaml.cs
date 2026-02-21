namespace WeClimb.Views;

public partial class ProfilePage : ContentPage
{
    public ProfilePage()
    {
        InitializeComponent();
    }
    
    private async void OnSettingsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new MyPage());
    }

}