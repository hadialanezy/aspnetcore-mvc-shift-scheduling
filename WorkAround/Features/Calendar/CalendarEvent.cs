using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WorkAround.Models;

namespace WorkAround.Features.Calendar
{
    public class CalendarEvent
    {
        [Key]
        public int Id { get; set; }
        public string Summary { get; set; }

        public string Organizer { get; set; }

        public string Description { get; set; }

        public string StartTime { get; set; }

        public string EndTime { get; set; }

        public string EmployeeId { get; set; }
        public Employee Employee { get; set; }

    }
}
