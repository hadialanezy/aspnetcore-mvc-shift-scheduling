using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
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