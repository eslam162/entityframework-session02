using System;
using System.Collections.Generic;
using System.Text;

namespace EventHub_Route_Efcore2.Entities
{
    public enum BadgeTier { Standard, VIP }
    public class Badge
    {
        public int Id { get; set; }
        public int BadgeNumber { get; set; }
        public DateTime IssueDate { get; set; }

        public BadgeTier Tier { get; set; }

        public int AttendeeId { get; set; }

        public Attendee Attendee { get; set; }
    }
}
