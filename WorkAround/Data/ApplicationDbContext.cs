using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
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
        protected override void OnModelCreating(ModelBuilder modelbuilder)
        {
            modelbuilder.Entity<Workspace>().HasData(
                new Workspace() {Name = "Rema 1000 Hasle"});
            modelbuilder.Entity<Employee>().HasData(
                new Employee()
                {
                    Name = "Ida Hauge", WorkspaceId = 1, Email = "ida@hauge.com", PhoneNumber = "+47 989 89 898"
                },
                new Employee()
                {
                    Name = "Hadi Alanezy", WorkspaceId = 1, Email = "hadi@alanezy.com", PhoneNumber = "+47 464 64 646"
                },
                new Employee()
                {
                    Name = "Johanne Stemre", WorkspaceId = 1, Email = "johanne@stemre.com", PhoneNumber = "+47 929 29 292"
                });
            modelbuilder.Entity<Shift>().HasData(
                new Shift()
                {
                    StartDate = new DateTime(2021, 09, 20, 8, 0, 0), EndDate = new DateTime(2021, 09, 20, 16, 0, 0),
                    WorkspaceId = 1
                },
                new Shift()
                {
                    StartDate = new DateTime(2021, 09, 20, 16, 0, 0), EndDate = new DateTime(2021, 09, 20, 23, 0, 0),
                    WorkspaceId = 1
                },
                new Shift()
                {
                    StartDate = new DateTime(2021, 09, 21, 12, 0, 0), EndDate = new DateTime(2021, 09, 21, 20, 0, 0),
                    WorkspaceId = 1
                },
                new Shift()
                {
                    StartDate = new DateTime(2021, 09, 22, 8, 0, 0), EndDate = new DateTime(2021, 09, 22, 16, 0, 0), WorkspaceId = 1
                });
        }
    }
}
