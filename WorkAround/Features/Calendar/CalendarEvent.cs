using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WorkAround.Features.Calendar
{
    public class CalendarEvent
    {
        public string Summary { get; set; }

        public string Organizer { get; set; }

        public string Description { get; set; }

        public string StartTime { get; set; }

        public string EndTime { get; set; }

    }
}
