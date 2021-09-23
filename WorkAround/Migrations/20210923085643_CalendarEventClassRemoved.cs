using Microsoft.EntityFrameworkCore.Migrations;

namespace WorkAround.Migrations
{
    public partial class CalendarEventClassRemoved : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CalendarEvent");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "C8D8D84F-1D0C-4CC7-B208-EB2CBE13DD4E",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "a4d9a7a3-30ae-4b6f-ad38-6c8193f95c97", "AQAAAAEAACcQAAAAEC4F4P0eY26GtyLsIMUn62PqonbvX0d9AStBaIPpo9xocysEq6HYdzTsgJe9B1kGAw==", "283caafa-4702-4374-b2c6-ab51b17b7bd9" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "D8D8D84F-1D0C-4CC7-B208-EB2CBE13DD4E",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "a4532540-d0c4-40b3-b961-a119bc9075fd", "AQAAAAEAACcQAAAAEJeOrMrRAqBC1FNov18h0uxEjeoexWXnwoJVZrr0FOG0ZSVvClB1IFKljuFgocHInQ==", "001a2510-608d-4c6a-98d7-699c4863dfcb" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "E8D8D84F-1D0C-4CC7-B208-EB2CBE13DD4E",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "699cedcf-6202-4dbb-871d-2b8beee44924", "AQAAAAEAACcQAAAAEPaj+43zo1WmQnd2yq3D9o7WViBVK4/z0OdQseulk+SH1Ue4B7z2mTcy9esFZolTXA==", "514cad3a-3e5d-45cd-bd09-3150cca3a61b" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CalendarEvent",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    EmployeeId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    EndTime = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Organizer = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartTime = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Summary = table.Column<string>(type: "nvarchar(max)", nullable: true)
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

            migrationBuilder.CreateIndex(
                name: "IX_CalendarEvent_EmployeeId1",
                table: "CalendarEvent",
                column: "EmployeeId1");
        }
    }
}
