using Microsoft.Extensions.Primitives;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventHub_Route_Efcore2.Entities
{
    public class OrganizerProfile
    {
        public int Id { get; set; }

        public string Bio { get; set; }

        public string WebsiteUrl { get; set; }

        public string LogoUrl { get; set; }

        public int OrganizerId { get; set; }

        public Organizer Organizer { get; set; }
    }
}
