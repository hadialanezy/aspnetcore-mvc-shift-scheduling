using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace WorkAround.Migrations
{
    public partial class CalendarEventDbSetAdded : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CalendarEvent",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Summary = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Organizer = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartTime = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EndTime = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    EmployeeId1 = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CalendarEvent", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CalendarEvent_AspNetUsers_EmployeeId1",
                        column: x => x.EmployeeId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "C8D8D84F-1D0C-4CC7-B208-EB2CBE13DD4E",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "cafaa8ca-5a01-4c79-a72e-90bed0505f94", "AQAAAAEAACcQAAAAEGGpuyPRxtLP5jYNA12fW2agtSKuXc4XPi+ugMbfecfBdNyvV1V7LuRQYLxI2JJvvA==", "1e229ee7-f6e8-45b9-9826-3194d48c5cd1" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "D8D8D84F-1D0C-4CC7-B208-EB2CBE13DD4E",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "fe85453c-53b9-4567-a5d6-a392291c3dcb", "AQAAAAEAACcQAAAAEISt9Nph7Kh2dhRpzpjdl6d8E9go5wVOtFMxBKe8BlQJiJmy1pC5QkS/Fw4MB+BLzA==", "efe73b6a-6858-451d-bf38-bf679163be0c" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "E8D8D84F-1D0C-4CC7-B208-EB2CBE13DD4E",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "598f1e40-3604-4387-9378-1f6fe03b922f", "AQAAAAEAACcQAAAAECGtmFuLs1VH+ON8a28spgPYXqXucBInHqUqg6HP1tJjHddQEv/3tPmchMBcUsmKpA==", "71382b25-8074-412c-a3cc-12e8a6fbc42b" });

            migrationBuilder.UpdateData(
                table: "Shift",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2021, 9, 27, 16, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2021, 9, 27, 8, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "Shift",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "EndDate", "StartDate", "Type" },
                values: new object[] { new DateTime(2021, 9, 27, 23, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2021, 9, 27, 15, 0, 0, 0, DateTimeKind.Unspecified), 2 });

            migrationBuilder.UpdateData(
                table: "Shift",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "EndDate", "StartDate", "Type" },
                values: new object[] { new DateTime(2021, 9, 28, 20, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2021, 9, 28, 12, 0, 0, 0, DateTimeKind.Unspecified), 1 });

            migrationBuilder.UpdateData(
                table: "Shift",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2021, 9, 30, 16, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2021, 9, 30, 8, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.CreateIndex(
                name: "IX_CalendarEvent_EmployeeId1",
                table: "CalendarEvent",
                column: "EmployeeId1");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CalendarEvent");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "C8D8D84F-1D0C-4CC7-B208-EB2CBE13DD4E",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "d0909e15-92b5-44ce-b824-93adf9574d34", "AQAAAAEAACcQAAAAEPZORLFKsvFwgX7OOnTXBA/hFUcUgxaQ94nTRpj+CrJKuILCxXxBHSIKfyTupH8h7w==", "264ed007-761d-4a6d-a160-ffad0a7528f4" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "D8D8D84F-1D0C-4CC7-B208-EB2CBE13DD4E",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "29318d95-fdca-4042-8d61-a5f80bf87194", "AQAAAAEAACcQAAAAEBe4396CGmOZdVjkZKpssYLo05XnCuMEiwVZQ93O21ijHj9SfkyJjAGUwkzD+vwkBg==", "c38fc6f8-7be8-4e08-b3be-58ddec67927c" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "E8D8D84F-1D0C-4CC7-B208-EB2CBE13DD4E",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "f66ecf48-33ed-44e0-9022-c8059e32ff39", "AQAAAAEAACcQAAAAEKFpdDtSaeNDpn8l8It6G6JHibTds1wKpW1bLJG3l93DW7vvAEw8p24dCIVtyPRt7A==", "d4672af0-c231-41af-b657-34f58dce5f33" });

            migrationBuilder.UpdateData(
                table: "Shift",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2021, 9, 20, 16, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2021, 9, 20, 8, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "Shift",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "EndDate", "StartDate", "Type" },
                values: new object[] { new DateTime(2021, 9, 20, 23, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2021, 9, 20, 16, 0, 0, 0, DateTimeKind.Unspecified), 0 });

            migrationBuilder.UpdateData(
                table: "Shift",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "EndDate", "StartDate", "Type" },
                values: new object[] { new DateTime(2021, 9, 21, 20, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2021, 9, 21, 12, 0, 0, 0, DateTimeKind.Unspecified), 0 });

            migrationBuilder.UpdateData(
                table: "Shift",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2021, 9, 22, 16, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2021, 9, 22, 8, 0, 0, 0, DateTimeKind.Unspecified) });
        }
    }
}
