using System;
using System.Collections.Generic;

namespace WeClimb.Models
{
    public interface IGuideUsers
    {
        void ProvideTips(int userId);
        List<ClimbingRoute> RecommendRoutes(int userId);
    }
}