using System;

namespace WeClimb.Models
{
    public class UserRouteLink
    {
        public string Id { get; set; }                  // ex: userId_routeId
        public string UserId { get; set; }              // referință doar la ID, nu obiect complet
        public string RouteId { get; set; }
        public double Rating { get; set; } = 0;
        public DateTime CompletedAt { get; set; } = DateTime.UtcNow;
        public bool Like { get; set; } = false;

        public UserRouteLink() { }

        public UserRouteLink(string userId, string routeId)
        {
            UserId = userId;
            RouteId = routeId;
            Id = $"{userId}_{routeId}";
        }
    }
}