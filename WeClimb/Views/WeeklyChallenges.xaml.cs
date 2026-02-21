using System;
using Microsoft.Maui.Controls;

namespace WeClimb.Views
{
    public partial class WeeklyChallenges : ContentPage
    {
        public WeeklyChallenges()
        {
            InitializeComponent();
        }

        private void OnBackClicked(object sender, EventArgs e)
        {
            Navigation.PopAsync();
        }

        private void OnChallengeDetailsClicked(object sender, EventArgs e)
        {
            var button = sender as ImageButton;
            var challengeId = button?.CommandParameter?.ToString();

            switch (challengeId)
            {
                case "peak_of_week":
                    // Navigate to the Peak of the Week challenge details
                    // Navigation.PushAsync(new ChallengeDetailsPage("peak_of_week"));
                    DisplayAlert("Challenge Selected", "Peak of the Week details", "OK");
                    break;
                case "vertical_path":
                    // Navigate to the Vertical Path challenge details
                    // Navigation.PushAsync(new ChallengeDetailsPage("vertical_path"));
                    DisplayAlert("Challenge Selected", "The Vertical Path details", "OK");
                    break;
                default:
                    // Handle unknown challenge
                    break;
            }
        }

        // Navigation methods for bottom bar
        private void OnHomeClicked(object sender, EventArgs e)
        {
            // Navigate to home page
        }

        private void OnSearchClicked(object sender, EventArgs e)
        {
            // Navigate to search page
        }

        private void OnAddClicked(object sender, EventArgs e)
        {
            // Show add options or navigate to create page
        }

        private void OnTargetClicked(object sender, EventArgs e)
        {
            // Navigate to targets/goals page
        }

        private void OnProfileClicked(object sender, EventArgs e)
        {
            // Navigate to profile page
        }
    }
}