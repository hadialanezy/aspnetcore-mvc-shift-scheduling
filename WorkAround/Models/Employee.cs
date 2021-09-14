using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace WorkAround.Models
{
    public class Employee : IdentityUser
    {
        [Required(ErrorMessage = "This field needs to be filled.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Workspace Id is missing.")]
        public int WorkspaceId { get; set; }
        public Workspace Workspace { get; set; }
    }
}
