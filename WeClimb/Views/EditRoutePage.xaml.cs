using System;
using Microsoft.Maui.Controls;
using WeClimb.Models;
using WeClimb.Services;

namespace WeClimb.Views
{
    public partial class EditRoutePage : ContentPage
    {
        private readonly UserService _userService;

        public EditRoutePage(FirebaseService firebase)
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

        private async void OnUpdateRouteClicked(object sender, EventArgs e)
        {
            try
            {
                string routeId = RouteIdEntry.Text;
                var patch = new ClimbingRoute();

                if (!string.IsNullOrWhiteSpace(NameEntry.Text))
                    patch.Name = NameEntry.Text;

                if (!string.IsNullOrWhiteSpace(DifficultyEntry.Text))
                    patch.Difficulty = DifficultyEntry.Text;

                if (!string.IsNullOrWhiteSpace(LocationEntry.Text))
                    patch.Location = LocationEntry.Text;

                if (!string.IsNullOrWhiteSpace(RouteTypeEntry.Text))
                    patch.RouteType = RouteTypeEntry.Text;

                if (!string.IsNullOrWhiteSpace(ImageUrlEntry.Text))
                    patch.ImageUrl = ImageUrlEntry.Text;

                if (!string.IsNullOrWhiteSpace(VideoUrlEntry.Text))
                    patch.VideoUrl = VideoUrlEntry.Text;

                if (!string.IsNullOrWhiteSpace(CreatedByIdEntry.Text))
                    patch.CreatedById = CreatedByIdEntry.Text;

                if (double.TryParse(RatingEntry.Text, out double rating) && rating > 0)
                    patch.AverageRating = rating;

                if (DeletedCheckBox.IsChecked)
                    patch.Deleted = true;

                await _userService.EditRoutePartialAsync(routeId, patch);
                Print("✅ Traseul a fost actualizat.");
            }
            catch (Exception ex)
            {
                Print($"❌ Eroare la actualizare traseu: {ex.Message}");
            }
        }
    }
}
