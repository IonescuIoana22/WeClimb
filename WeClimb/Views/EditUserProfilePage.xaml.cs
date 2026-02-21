using System;
using System.Collections.Generic;
using Microsoft.Maui.Controls;
using WeClimb.Models;
using WeClimb.Services;

namespace WeClimb.Views
{
    public partial class EditUserProfilePage : ContentPage
    {
        private readonly UserService _userService;

        public EditUserProfilePage(FirebaseService firebase)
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

        private async void OnUpdateProfileClicked(object sender, EventArgs e)
        {
            try
            {
                string userId = UserIdEntry.Text;
                var patch = new User();

                if (!string.IsNullOrWhiteSpace(UsernameEntry.Text))
                    patch.Username = UsernameEntry.Text;

                if (!string.IsNullOrWhiteSpace(FirstNameEntry.Text))
                    patch.FirstName = FirstNameEntry.Text;

                if (!string.IsNullOrWhiteSpace(SecondNameEntry.Text))
                    patch.SecondName = SecondNameEntry.Text;

                if (!string.IsNullOrWhiteSpace(EmailEntry.Text))
                    patch.Email = EmailEntry.Text;

                if (!string.IsNullOrWhiteSpace(PasswordEntry.Text))
                    patch.Password = PasswordEntry.Text;

                if (!string.IsNullOrWhiteSpace(RoleEntry.Text))
                    patch.Role = RoleEntry.Text;

                if (!string.IsNullOrWhiteSpace(BioEntry.Text))
                    patch.Bio = BioEntry.Text;

                if (!string.IsNullOrWhiteSpace(ProfileImageEntry.Text))
                    patch.ProfileImage = ProfileImageEntry.Text;

                if (int.TryParse(AgeEntry.Text, out int age) && age > 0)
                {
                    patch.Age = age;
                    patch.isAdult = age >= 18;
                }

                await _userService.EditUserPartialAsync(userId, patch);
                Print("✅ Profil actualizat cu succes!");
            }
            catch (Exception ex)
            {
                Print("❌ Eroare la actualizarea profilului: " + ex.Message);
            }
        }
    }
}
