using System;

namespace WeClimb.Models
{
    /// <summary>
    /// Categories of users your factory can create.
    /// </summary>
    public enum UserCategory
    {
        Client,
        Setter
    }

    /// <summary>
    /// Simple Factory for User objects.  
    /// It knows only about the two high‑level categories.
    /// </summary>
    public static class UserFactory
    {
        /// <summary>
        /// Creates a new User of the given category.
        /// </summary>
        /// <param name="category">Client or Setter</param>
        /// <param name="username">Username/login</param>
        /// <param name="firstName">First name</param>
        /// <param name="secondName">Second name</param>
        /// <param name="email">Email address</param>
        /// <param name="password">Password (plain or hashed)</param>
        /// <returns>A new User instance (Client or Setter)</returns>
        public static User Create(
            UserCategory category,
            string username,
            string firstName,
            string secondName,
            string email,
            string password
        )
        {
            switch (category)
            {
                case UserCategory.Client:
                    // Assumes Client has a matching constructor
                    return new Client(username, firstName, secondName, email, password);

                case UserCategory.Setter:
                    // Assumes Setter has a matching constructor
                    return new Setter(username, firstName, secondName, email, password);

                default:
                    throw new ArgumentException($"Unknown user category '{category}'", nameof(category));
            }
        }
    }
}