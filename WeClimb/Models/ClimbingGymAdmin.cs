using System;

namespace WeClimb.Models
{
    public class ClimbingGymAdmin : Setter
    {
        public ClimbingGymAdmin(
            string username,
            string firstName,
            string secondName,
            string email,
            string password
        ) : base(username, firstName, secondName, email, password)
        {
            // any Admin-specific init
        }
        // Methods
        public void AddRoute(ClimbingRoute route)
        {
            // Implementation to be added
        }

        public void DeleteRoute(int routeId)
        {
            // Implementation to be added
        }
    }
}