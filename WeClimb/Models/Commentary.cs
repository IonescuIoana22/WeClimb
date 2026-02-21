using System;
using System.Collections.Generic;

namespace WeClimb.Models
{
    public class Commentary
    {
        // Cheie primară
        public string Id { get; set; }

        // Relație cu utilizatorul care a scris comentariul
        public User User { get; set; }      // obiect întreg
        public string UserId { get; set; }  // opțional, pentru mapare simplă în Firebase

        public string Text { get; set; }
        public bool Deleted { get; set; }
        public DateTime CreatedAt { get; set; }

        // Constructor fără parametri (necesar pentru deserializare Firebase / ORM)
        public Commentary()
        {
            CreatedAt = DateTime.UtcNow;
            Deleted = false;
        }
    }
}