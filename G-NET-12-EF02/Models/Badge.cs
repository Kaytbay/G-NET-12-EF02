using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_12_EF02.Models
{
    public enum BadgeTier
    {
        Standard,
        VIP
    }
    internal class Badge
    {
        public int Id { get; set; }

        public DateTime DateIssue { get; set; }
        public  BadgeTier Tier { get; set; }

        public Attendee BadgeOwner { get; set; }

        public int BadgeOwnerId { get; set; }


    }
}
