using System;

namespace WeClimb.Models
{
    public class Stats
    {
        // Properties
        public int Id { get; set; }
        public int UserId { get; set; }
        public int TotalCompleted { get; set; }
        public string AverageDiff { get; set; }
        public string TopDiff { get; set; }
        public DateTime LastActive { get; set; }
    }
}