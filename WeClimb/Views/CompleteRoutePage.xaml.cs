using System;
using Microsoft.Maui.Controls;
using WeClimb.Services;

namespace WeClimb.Views
{
    public partial class CompleteRoutePage : ContentPage
    {
        private readonly UserService _userService;

        public CompleteRoutePage(FirebaseService firebase)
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

        private async void OnCompleteRouteClicked(object sender, EventArgs e)
        {
            try
            {
                string userId = UserIdEntry.Text;
                string routeId = RouteIdEntry.Text;

                await _userService.CompleteRouteAsync(userId, routeId);
                Print($"✅ Traseul {routeId} a fost marcat ca finalizat de userul {userId}.");
            }
            catch (Exception ex)
            {
                Print($"❌ Eroare la completarea traseului: {ex.Message}");
            }
        }
    }
}