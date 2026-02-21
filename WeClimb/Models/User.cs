using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WeClimb.Models
{
    public class User
    {
        // Properties
        public string? Username { get; set; }
        public string? FirstName { get; set; }
        public string? SecondName { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public string? Role { get; set; }
        public string? Bio { get; set; }
        public string? ProfileImage { get; set; }
        public DateTime CreatedAt { get; set; }
        public int Age { get; set; }
        public bool isAdult { get; set; }

        public ClimbingRoute? CompletedRoute { get; set; }
        public List<ClimbingRoute>? FavoriteRoutes { get; set; }
        public List<ClimbingRoute>? OngoingRoutes { get; set; }

        // ✅ Required for JSON deserialization from Firebase
        public User()
        {
            FavoriteRoutes = new List<ClimbingRoute>();
            OngoingRoutes = new List<ClimbingRoute>();
        }

        public User(
            string username,
            string firstName,
            string secondName,
            string email,
            string password
        )
        {
            Username = username;
            FirstName = firstName;
            SecondName = secondName;
            Email = email;
            Password = password;
            CreatedAt = DateTime.UtcNow;
        }

        public User(
            string email,
            string username,
            string firstName,
            string secondName,
            string password,
            string role,
            string bio,
            string profileImage,
            int age
        )
        {
            Email = email;
            Username = username;
            FirstName = firstName;
            SecondName = secondName;
            Password = password;
            Role = role;
            ProfileImage = profileImage;
            CreatedAt = DateTime.UtcNow;
            Age = age;
            isAdult = age >= 18;
            Bio = bio;
            FavoriteRoutes = new List<ClimbingRoute>();
            OngoingRoutes = new List<ClimbingRoute>();
        }

        // Methods (placeholders)
        public bool Login() => false;
        public bool Register() => false;
        public bool EditProfile() => false;
        public bool DeleteProfile() => false;
        public bool ChangeProfileImage() => false;
        public bool ChangePassword() => false;
        public bool ResetPassword() => false;
    }
}