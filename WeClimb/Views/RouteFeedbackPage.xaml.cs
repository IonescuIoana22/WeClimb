using System;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using WeClimb.Services;
using System.IO;
using Microsoft.Maui.Storage;
namespace WeClimb.Views
{
    public partial class RouteFeedbackPage : ContentPage
    {
        private readonly UserService _userService;

        public RouteFeedbackPage(FirebaseService firebase)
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

        private async void OnAddRatingClicked(object sender, EventArgs e)
        {
            try
            {
                string userId = UserIdEntry.Text;
                string routeId = RouteIdEntry.Text;
                double rating = double.Parse(RatingEntry.Text);

                await _userService.AddRatingToRouteAsync(userId, routeId, rating);
                Print($"✅ Rating {rating} adăugat pentru traseu {routeId}");
            }
            catch (Exception ex)
            {
                Print($"❌ Eroare la adăugarea ratingului: {ex.Message}");
            }
        }

        private async void OnLikeClicked(object sender, EventArgs e)
        {
            try
            {
                string userId = UserIdEntry.Text;
                string routeId = RouteIdEntry.Text;

                await _userService.SetLikeForRouteAsync(userId, routeId, true);
                Print($"👍 Like adăugat pentru traseu {routeId}");
            }
            catch (Exception ex)
            {
                Print($"❌ Eroare la like: {ex.Message}");
            }
        }

        private async void OnUnlikeClicked(object sender, EventArgs e)
        {
            try
            {
                string userId = UserIdEntry.Text;
                string routeId = RouteIdEntry.Text;

                await _userService.SetLikeForRouteAsync(userId, routeId, false);
                Print($"👎 Like retras pentru traseu {routeId}");
            }
            catch (Exception ex)
            {
                Print($"❌ Eroare la unlike: {ex.Message}");
            }
        }
    }
}
