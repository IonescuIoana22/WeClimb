using System;

namespace WeClimb.Models
{
    public class CommentaryRouteLink
    {
        public string Id { get; set; }              // ex: "comment123_route456"
        public string CommentaryId { get; set; }    // referință comentariu
        public string RouteId { get; set; }         // referință traseu

        public CommentaryRouteLink() { }

        public CommentaryRouteLink(string commentaryId, string routeId)
        {
            CommentaryId = commentaryId;
            RouteId = routeId;
            Id = $"{commentaryId}_{routeId}";
        }
    }
}