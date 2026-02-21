using System;
using System.Collections.Generic;

namespace WeClimb.Models
{
    /// <summary>
    /// Thread-safe singleton for in-memory application state.
    /// Holds all users and climbing routes.
    /// </summary>
    public sealed class App
    {
        // Single instance and lock for thread safety
        private static App? _instance;
        private static readonly object Lock = new object();

        /// <summary>
        /// Global access point for the single App instance.
        /// </summary>
        public static App Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (Lock)
                    {
                        if (_instance == null)
                            _instance = new App();
                    }
                }
                return _instance;
            }
        }

        /// <summary>
        /// Private constructor prevents external instantiation.
        /// </summary>
        private App()
        {
            Users  = new List<User>();
            Routes = new List<ClimbingRoute>();
        }

        /// <summary>In-memory list of all registered users.</summary>
        public List<User> Users { get; }

        /// <summary>In-memory list of all climbing routes.</summary>
        public List<ClimbingRoute> Routes { get; }

        // ----- User Operations -----

        public User FindUserById(int id)        => throw new NotImplementedException();
        public User FindUserByUsername(string username) => throw new NotImplementedException();
        public void AddUser(User user)          => throw new NotImplementedException();
        public bool RemoveUser(int id)          => throw new NotImplementedException();

        // ----- Route Operations -----

        public ClimbingRoute FindRouteById(int id)  => throw new NotImplementedException();
        public ClimbingRoute FindRouteByName(string name) => throw new NotImplementedException();
        public void AddRoute(ClimbingRoute route) => throw new NotImplementedException();
        public bool RemoveRoute(int id)           => throw new NotImplementedException();

        // ----- Utility Methods -----

        public IEnumerable<User> GetAllUsers()     => throw new NotImplementedException();
        public IEnumerable<ClimbingRoute> GetAllRoutes() => throw new NotImplementedException();
    }
}
