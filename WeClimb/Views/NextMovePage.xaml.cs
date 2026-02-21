using System;
using Microsoft.Maui.Controls;

namespace WeClimb.Views
{
    public partial class NextMovePage : ContentPage
    {
        public NextMovePage()
        {
            InitializeComponent();
        }

        private void OnBackClicked(object sender, EventArgs e)
        {
            // Navigation.PopAsync();
        }

        private void OnLogClimbClicked(object sender, EventArgs e)
        {
            // Navigation.PushAsync(new LogClimbPage());
        }

        private void OnCreateTrackClicked(object sender, EventArgs e)
        {
            // Navigation.PushAsync(new CreateTrackPage());
        }
    }
}