using System;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using WeClimb.Services;

namespace WeClimb.Views
{
    public partial class LoginPage : ContentPage
    {
        private bool _isPasswordVisible = false;
        private readonly IAuthService _authService;

        public LoginPage()
        {
            InitializeComponent();
            _authService = null;
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(UsernameEntry.Text))
            {
                await DisplayAlert("Error", "Please enter your username or email", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(PasswordEntry.Text))
            {
                await DisplayAlert("Error", "Please enter your password", "OK");
                return;
            }

            // Show loading indicator
            LoginButton.IsEnabled = false;
            LoginButton.Text = "Logging in...";

            try
            {
                // Use the auth service to authenticate
                bool isAuthenticated = await _authService.LoginAsync(UsernameEntry.Text, PasswordEntry.Text);

                if (isAuthenticated)
                {
                    // Navigate to main page
                    // If using Shell navigation:
                    // await Shell.Current.GoToAsync("//MainPage");
                    
                    // For now, just show a success message
                    await DisplayAlert("Success", "Login successful!", "OK");
                    
                    // TODO: Navigate to your main page after successful login
                    // Application.Current.MainPage = new AppShell();
                }
                else
                {
                    await DisplayAlert("Error", "Invalid username or password", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"An error occurred: {ex.Message}", "OK");
            }
            finally
            {
                // Restore button state
                LoginButton.IsEnabled = true;
                LoginButton.Text = "Login";
            }
        }

        private void OnPasswordVisibilityToggled(object sender, EventArgs e)
        {
            _isPasswordVisible = !_isPasswordVisible;
            PasswordEntry.IsPassword = !_isPasswordVisible;
            
            // TODO: Update the eye icon to match the state
        }

        private async void OnForgotPasswordTapped(object sender, EventArgs e)
        {
            // TODO: Navigate to forgot password page
            // await Shell.Current.GoToAsync("ForgotPasswordPage");
            await DisplayAlert("Forgot Password", "Coming soon!", "OK");
        }

        private async void OnRegisterTapped(object sender, EventArgs e)
        {
            // TODO: Navigate to registration page
            // await Shell.Current.GoToAsync("RegistrationPage");
            await DisplayAlert("Register", "Coming soon!", "OK");
        }

        private async void OnGoogleLoginClicked(object sender, EventArgs e)
        {
            // TODO: Implement Google login
            await DisplayAlert("Google Login", "Coming soon!", "OK");
        }

        private async void OnFacebookLoginClicked(object sender, EventArgs e)
        {
            // TODO: Implement Facebook login
            await DisplayAlert("Facebook Login", "Coming soon!", "OK");
        }

        private async void OnAppleLoginClicked(object sender, EventArgs e)
        {
            // TODO: Implement Apple login
            await DisplayAlert("Apple Login", "Coming soon!", "OK");
        }
    }
}
