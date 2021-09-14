using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using WorkAround.Models;

namespace WorkAround.Data
{
    public class ApplicationDbContext : IdentityDbContext<Employee>
    {
        public DbSet<Workspace> Workspace { get; set; }
        public DbSet<Shift> Shift { get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
    }
}
