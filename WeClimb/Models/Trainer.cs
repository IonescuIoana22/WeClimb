using System;
using System.Collections.Generic;

namespace WeClimb.Models
{
    public class Trainer : Setter
    {
        public Trainer(
            string username,
            string firstName,
            string secondName,
            string email,
            string password
        ) : base(username, firstName, secondName, email, password)
        {
            // any Trainer-specific init
        }
        // Methods
        public void ProvideTips(int userId)
        {
            // Implementation to be added
        }

        public List<ClimbingRoute> RecommendRoutes(int userId)
        {
            // Implementation to be added
            return new List<ClimbingRoute>();
        }
    }
}