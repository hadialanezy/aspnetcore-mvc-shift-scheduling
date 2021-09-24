using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;
using WorkAround.Models;

namespace WorkAround.Data
{
    public class ApplicationDbContext : IdentityDbContext<Employee>
    {
        public DbSet<Employee> Employee { get; set; }
        public DbSet<Workspace> Workspace { get; set; }
        public DbSet<Shift> Shift { get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        //Alternative constructor without DbContextOptions for testing (delete if no workie)
        public ApplicationDbContext()
        { }

        protected override void OnModelCreating(ModelBuilder modelbuilder)
        {
            const string password = "Academy2!";
            var ph = new PasswordHasher<Employee>();
            var idaGuid = "C8D8D84F-1D0C-4CC7-B208-EB2CBE13DD4E";
            var johanneGuid = "D8D8D84F-1D0C-4CC7-B208-EB2CBE13DD4E";
            var hadiGuid = "E8D8D84F-1D0C-4CC7-B208-EB2CBE13DD4E";

            modelbuilder.Entity<Workspace>().HasData(
                new Workspace() { Id = 1, Name = "Rema 1000 Hasle" });

            var employees = new List<Employee>
            {
                new()
                {
                    Id = idaGuid,
                    Name = "Ida Hauge",
                    UserName = "ida@hauge.com",
                    NormalizedUserName = "IDA@HAUGE.COM",
                    WorkspaceId = 1,
                    Role = RoleType.Deltid,
                    Email = "ida@hauge.com",
                    NormalizedEmail = "IDA@HAUGE.COM",
                    PhoneNumber = "+47 989 89 898",
                    EmailConfirmed = true
                },
                new()
                {
                    Id = hadiGuid,
                    Name = "Hadi Alanezy",
                    UserName = "hadi@alanezy.com",
                    NormalizedUserName = "HADI@ALANEZY.COM",
                    WorkspaceId = 1,
                    Role = RoleType.Tilkallingsvikar,
                    NormalizedEmail = "HADI@ALANEZY.COM",
                    Email = "hadi@alanezy.com",
                    PhoneNumber = "+47 464 64 646",
                    EmailConfirmed = true
                },
                new()
                {
                    Id = johanneGuid,
                    Name = "Johanne Stemre",
                    UserName = "johanne@stemre.com",
                    NormalizedUserName = "JOHANNE@STEMRE.COM",
                    WorkspaceId = 1,
                    Role = RoleType.Deltid,
                    Email = "johanne@stemre.com",
                    NormalizedEmail = "JOHANNE@STEMRE.COM",
                    PhoneNumber = "+47 929 29 292",
                    EmailConfirmed = true
                }
            };

            foreach (var employee in employees)
            {
                var hash = ph.HashPassword(employee, password);
                employee.PasswordHash = hash;
            }

            modelbuilder.Entity<Employee>().HasData(employees);

            modelbuilder.Entity<Shift>().HasData(
                new Shift()
                {
                    Id = 1,
                    Type = ShiftType.Tidligvakt,
                    StartDate = new DateTime(2021, 09, 27, 8, 0, 0), 
                    EndDate = new DateTime(2021, 09, 27, 16, 0, 0),
                    WorkspaceId = 1
                },
                new Shift()
                {
                    Id = 2,
                    Type = ShiftType.Senvakt,
                    StartDate = new DateTime(2021, 09, 27, 15, 0, 0),
                    EndDate = new DateTime(2021, 09, 27, 23, 0, 0),
                    WorkspaceId = 1
                },
                new Shift()
                {
                    Id = 3,
                    Type = ShiftType.Mellomvakt,
                    StartDate = new DateTime(2021, 09, 28, 12, 0, 0),
                    EndDate = new DateTime(2021, 09, 28, 20, 0, 0),
                    WorkspaceId = 1
                },
                new Shift()
                {
                    Id = 4,
                    Type = ShiftType.Tidligvakt,
                    StartDate = new DateTime(2021, 09, 30, 8, 0, 0),
                    EndDate = new DateTime(2021, 09, 30, 16, 0, 0),
                    WorkspaceId = 1
                },
                new Shift() 
                {
                    Id = 5,
                    Type = ShiftType.Tidligvakt,
                    StartDate = new DateTime(2021, 9, 29, 8, 0, 0),
                    EndDate = new DateTime(2021, 9, 29, 16, 0, 0),
                    WorkspaceId = 1
                },
                new Shift() {
                    Id = 6,
                    Type = ShiftType.Senvakt,
                    StartDate = new DateTime(2021, 10, 01, 15, 0, 0),
                    EndDate = new DateTime(2021, 10, 01, 23, 0, 0),
                    WorkspaceId = 1
                },
                new Shift() {
                    Id = 7,
                    Type = ShiftType.Senvakt,
                    StartDate = new DateTime(2021, 9, 28, 15, 0, 0),
                    EndDate = new DateTime(2021, 9, 28, 23, 0, 0),
                    WorkspaceId = 1
                },
                new Shift() {
                    Id = 8,
                    Type = ShiftType.Tidligvakt,
                    StartDate = new DateTime(2021, 9, 30, 8, 0, 0),
                    EndDate = new DateTime(2021, 9, 30, 16, 0, 0),
                    WorkspaceId = 1
                });
                
            base.OnModelCreating(modelbuilder);

        }
    }
}
