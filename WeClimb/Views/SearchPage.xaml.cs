using Microsoft.Maui.Controls;

namespace WeClimb.Views
{
    public partial class SearchPage : ContentPage
    {
        public SearchPage()
        {
            InitializeComponent();
        }

        private void OnBackClicked(object sender, EventArgs e)
        {
            // Navigate back to the previous page
            Navigation.PopAsync();
        }

        private void OnSearchPressed(object sender, EventArgs e)
        {
            string query = SearchInput.Text?.Trim();

            if (string.IsNullOrEmpty(query))
            {
                DisplayAlert("Search", "Please enter a search term.", "OK");
                return;
            }

            // Simulate search logic - for now, always show "no results"
            DisplayAlert("Search", $"No result for {query}", "OK");
        }

        private void OnTrySomethingElseTapped(object sender, EventArgs e)
        {
            // Clear the search bar for a new attempt
            SearchInput.Text = string.Empty;
        }
    }
}