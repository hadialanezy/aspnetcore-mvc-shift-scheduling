using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using WorkAround.Features.Calendar;

namespace WorkAround.Models
{
    public enum RoleType {
        Deltid,
        Heltid,
        Tilkallingsvikar,
        
    }
    
    public class Employee : IdentityUser
    {
        [Required(ErrorMessage = "This field needs to be filled.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Employee has to be assigned to a role.")]
        public RoleType Role { get; set; }

        [Required(ErrorMessage = "Workspace Id is missing.")]
        public int WorkspaceId { get; set; }
        public Workspace Workspace { get; set; }
        public List<Shift> Shifts { get; set; } = new();
        public List<CalendarEvent> CalendarEvents { get; set; } = new();
    }
}
