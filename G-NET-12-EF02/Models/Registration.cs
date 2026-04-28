using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_12_EF02.Models
{
    internal class Registration
    {
        public string? Note { get; set; }
        public DateTime RegistrationDate { get; set; }

        public Attendee Owner { get; set; }
        public int OwnerId { get; set; }

        public Event Event { get; set; }
        public int EventId { get; set; }

    }
}
