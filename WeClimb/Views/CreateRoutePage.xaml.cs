using System;
using Microsoft.Maui.Controls;
using WeClimb.Services;

namespace WeClimb.Views
{
    public partial class CreateRoutePage : ContentPage
    {
        private readonly UserService _userService;

        public CreateRoutePage(FirebaseService firebase)
        {
            InitializeComponent();
            _userService = new UserService(firebase);
        }

        private void Print(string message)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                DebugOutput.Text += "\n" + message;
            });
        }

        private async void OnCreateRouteClicked(object sender, EventArgs e)
        {
            try
            {
                await _userService.CreateNewRouteAsync(
                    CreatedByIdEntry.Text,
                    NameEntry.Text,
                    DifficultyEntry.Text,
                    LocationEntry.Text,
                    RouteTypeEntry.Text,
                    ImageUrlEntry.Text,
                    VideoUrlEntry.Text
                );

                Print("✅ Traseul a fost creat cu succes.");
            }
            catch (Exception ex)
            {
                Print($"❌ Eroare la crearea traseului: {ex.Message}");
            }
        }
    }
}