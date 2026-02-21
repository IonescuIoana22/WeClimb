using System;

namespace WeClimb.Models
{
    public class ClimbingRoute
    {
        // Cheie primară
        public int Id { get; set; }

        // Informații despre traseu
        public string Name { get; set; }
        public string Difficulty { get; set; }      // ex: V1, V2, ... V17
        public string Location { get; set; }        // ex: "Cheile Turzii"
        public string RouteType { get; set; }       // ex: "bouldering", "sport", etc.
        public string ImageUrl { get; set; }
        public string VideoUrl { get; set; }

        // Alte atribute
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool Deleted { get; set; } = false;
        public double AverageRating { get; set; } = 0.0;

        // Relație cu utilizatorul care a creat traseul
        public User CreatedBy { get; set; }         // obiectul User
        public string CreatedById { get; set; }     // doar ID-ul utilizatorului (pentru Firebase sau ORM-uri)

        // Constructor fără parametri
        public ClimbingRoute() { }
    }
}