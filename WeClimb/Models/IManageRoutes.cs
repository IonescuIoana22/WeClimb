using System;

namespace WeClimb.Models
{
    public interface IManageRoutes
    {
        void AddRoute(ClimbingRoute route);
        void DeleteRoute(int routeId);
    }
}