using System;

namespace WeClimb.Models
{
    public class Client : User
    {
        // This constructor must match the factory signature
        public Client(
            string username,
            string firstName,
            string secondName,
            string email,
            string password
        ) : base(username, firstName, secondName, email, password)
        {
            // any client-specific initialization
        }

        // Additional Client-only methods/properties here…
    }
}