using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Razor.Language.Intermediate;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting.Internal;
using NUnit.Framework;
using NUnit.Framework.Internal;
using WorkAround.Controllers;
using WorkAround.Controllers.Requests;
using WorkAround.Data;
using WorkAround.Models;

namespace WorkAroundTests
{
    public class Tests
    {
        private ApplicationDbContext _context;

		[OneTimeSetUp]
		public void OneTimeSetup()
		{
            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
            optionsBuilder.UseSqlServer(@"Server = (localdb)\MSSQLLocalDB;" +
                                        "Database = WorkAround;" +
                                        "Trusted_Connection = True;" +
                                        "MultipleActiveResultSets = true");

            _context = new ApplicationDbContext(optionsBuilder.Options);
        }

     

        [Test]
        public async Task Test_AddAndGetShift()
        {
            var controller = new AdminApiController(_context);
            var workspace = new Workspace() { Name = "Rema" };
            _context.Workspace.Add(workspace);

            var shift = new Shift()
            {
                Type = ShiftType.Tidligvakt,
                StartDate = new DateTime(2021, 09, 27, 8, 0, 0),
                EndDate = new DateTime(2021, 09, 27, 16, 0, 0),
                WorkspaceId = 1
            };

            var createShift =await controller.CreateShift(shift);
            var getShift =await controller.GetOneShift(1);
            Assert.AreEqual(createShift.Value,getShift.Value);
        }

        [Test]
        public async Task Test_DeleteShift()
        {
            var controller = new AdminApiController(_context);
            var workspace = new Workspace() { Name = "Rema" };
            _context.Workspace.Add(workspace);

            var shift = new Shift() {
                Type = ShiftType.Tidligvakt,
                StartDate = new DateTime(2021, 09, 27, 8, 0, 0),
                EndDate = new DateTime(2021, 09, 27, 16, 0, 0),
                WorkspaceId = 1
            };
            await controller.CreateShift(shift);
            var result = await controller.DeleteShift(1);
            if (result is NoContentResult noContentResult) Assert.AreEqual(204, noContentResult.StatusCode);
        }




        //TODO Create class with test methods for adding/pulling info to/from db
        [Test]
		public void Test_GiveAShiftToIda()
        {
            var ida = new Employee() {Id = "1"};
            var shift = new Shift();
            shift.TakeShift(ida.Id);

			Assert.AreEqual(shift.EmployeeId, ida.Id);
        }
	}
}