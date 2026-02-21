using System;

namespace WeClimb.Models
{
    public class Setter : User
    {
        public Setter(
            string username,
            string firstName,
            string secondName,
            string email,
            string password
        ) : base(username, firstName, secondName, email, password)
        {
            // any setter-specific initialization
        }

        // Additional Setter-only methods/properties here…
    }
}