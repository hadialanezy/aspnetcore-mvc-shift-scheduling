using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using WorkAround.Data;

namespace WorkAroundTests
{
    public class Tests
    {
		[OneTimeSetUp]
		public void OneTimeSetup()
		{
			using ApplicationDbContext db = new();
			db.Database.EnsureDeleted();
			db.Database.Migrate();
			// NOTE: Instead of Migrate(), above, could use EnsureCreated().
			//       But Migrate() is better as long as we have the migration data:
			//       EnsureCreated() won't let us add more migrations later.
			//db.Database.EnsureCreated();
		}


		// NOTE: [Setup] marks a method to be called over and over, before EACH test.
		[SetUp]
		public void Setup()
		{
			using ApplicationDbContext db = new();
			// NOTE: Because of cascading delete by default, these two deletes 
			//       removes everything from the other tables as well.
			db.RemoveRange(db.Workspace);
			db.RemoveRange(db.Employee);
			db.RemoveRange(db.Shift);

			// To restart IDENTITY counting at 1 for the tables with auto-incrementing PKs:
			// (Hardcoded tablenames - doublecheck singular/plural vs. your naming convention.)
			db.Database.ExecuteSqlRaw("DBCC CHECKIDENT('Workspace', RESEED, 1)");
			db.Database.ExecuteSqlRaw("DBCC CHECKIDENT('Employee', RESEED, 1)");
			db.Database.ExecuteSqlRaw("DBCC CHECKIDENT('Shift', RESEED, 1)");

			db.SaveChanges();
		}

		//TODO Create class with test methods for adding/pulling info to/from db
		[Test]
		public void Test_AddThreeSamuraisListNamesOfThoseWithWesternHairstyles()
		{
			//EFMethods.AddOneSamurai(new Samurai() { Name = "Williams Adams", Hairstyle = Hairstyle.Western });
			//EFMethods.AddOneSamurai(new Samurai() { Name = "Tokugawa Leyasu", Hairstyle = Hairstyle.Oicho });
			//EFMethods.AddOneSamurai(new Samurai() { Name = "Jan Joosten", Hairstyle = Hairstyle.Western });
			//List<string> result = EfTddMethods.ReadAlphabeticallyAllSamuraiNamesWithSpecificHairstyle(Hairstyle.Western);
			//CollectionAssert.AreEqual(new[] { "Jan Joosten", "Williams Adams" }, result.ToArray());
		}
	}
}