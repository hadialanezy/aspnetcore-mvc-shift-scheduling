using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WorkAround.Models;

namespace WorkAround.Controllers.Requests
{
    public class CreateEmployeeRequest
    {
        public string Name { get; set; }
        public int WorkspaceId { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public bool EmailConfirmed { get; set; }
        public RoleType Role { get; set; }

    }

    public class UpdateEmployeeRequest
    {
        public string Name { get; set; }
        public int WorkspaceId { get; set; }
        public RoleType Role { get; set; }
    }
}
