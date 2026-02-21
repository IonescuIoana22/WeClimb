using System;
using System.Threading.Tasks;

namespace WeClimb.Services
{
    public interface IAuthService
    {
        Task<bool> LoginAsync(string username, string password);
        Task LogoutAsync();
        bool IsAuthenticated { get; }
    }

    public class AuthService : IAuthService
    {
        public bool IsAuthenticated { get; private set; }

        public async Task<bool> LoginAsync(string username, string password)
        {
            // TODO: Implement actual authentication with your backend API
            
            // Simulate network delay
            await Task.Delay(1000);
            
            // For demo purposes only - replace with actual authentication logic
            if (username == "user@example.com" && password == "password")
            {
                IsAuthenticated = true;
                return true;
            }
            
            IsAuthenticated = false;
            return false;
        }

        public async Task LogoutAsync()
        {
            // TODO: Implement logout logic (clear tokens, etc.)
            await Task.Delay(500); // Simulate network request
            IsAuthenticated = false;
        }
    }
}