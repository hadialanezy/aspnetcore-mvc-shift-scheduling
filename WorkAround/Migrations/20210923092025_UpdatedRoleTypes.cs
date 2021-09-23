using Microsoft.EntityFrameworkCore.Migrations;

namespace WorkAround.Migrations
{
    public partial class UpdatedRoleTypes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CalendarEvent_AspNetUsers_EmployeeId1",
                table: "CalendarEvent");

            migrationBuilder.DropIndex(
                name: "IX_CalendarEvent_EmployeeId1",
                table: "CalendarEvent");

            migrationBuilder.DropColumn(
                name: "EmployeeId1",
                table: "CalendarEvent");

            migrationBuilder.AlterColumn<string>(
                name: "EmployeeId",
                table: "CalendarEvent",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "C8D8D84F-1D0C-4CC7-B208-EB2CBE13DD4E",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "2033cd01-f3e3-4df0-8991-1e94adacffbb", "AQAAAAEAACcQAAAAEHLFZGfluNMiSEXAKHAsRfuMkMESNa1iY+LIt7StcLig8nWzwcQjRLDdTrrpzWr0hA==", "19740549-da7c-4381-b62a-bd3c16b769ed" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "D8D8D84F-1D0C-4CC7-B208-EB2CBE13DD4E",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "7c48e703-f0a0-4f74-98ec-61ba80af57a9", "AQAAAAEAACcQAAAAED6oB4Es0CApr9KjsDoq5AvN0pXcW9TljkLRlIqCDyMKZyO3ugHrpgSCwb30n4ZvrQ==", "b80de0d0-f1d9-417f-8a2b-5bb3773b68bf" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "E8D8D84F-1D0C-4CC7-B208-EB2CBE13DD4E",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "Role", "SecurityStamp" },
                values: new object[] { "84b45c1f-4f50-406b-86ef-63be86b64933", "AQAAAAEAACcQAAAAEM17ti3RQV0WowapFmhILc6cwPyV1CcjH/0rIXIKoft2W8tX3KoRG/IZ1SUW6dSluQ==", 2, "79f5b6ff-0c96-47cd-897a-2183951a8c9c" });

            migrationBuilder.CreateIndex(
                name: "IX_CalendarEvent_EmployeeId",
                table: "CalendarEvent",
                column: "EmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_CalendarEvent_AspNetUsers_EmployeeId",
                table: "CalendarEvent",
                column: "EmployeeId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CalendarEvent_AspNetUsers_EmployeeId",
                table: "CalendarEvent");

            migrationBuilder.DropIndex(
                name: "IX_CalendarEvent_EmployeeId",
                table: "CalendarEvent");

            migrationBuilder.AlterColumn<int>(
                name: "EmployeeId",
                table: "CalendarEvent",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeId1",
                table: "CalendarEvent",
                type: "nvarchar(450)",
                nullable: true);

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
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "Role", "SecurityStamp" },
                values: new object[] { "598f1e40-3604-4387-9378-1f6fe03b922f", "AQAAAAEAACcQAAAAECGtmFuLs1VH+ON8a28spgPYXqXucBInHqUqg6HP1tJjHddQEv/3tPmchMBcUsmKpA==", 0, "71382b25-8074-412c-a3cc-12e8a6fbc42b" });

            migrationBuilder.CreateIndex(
                name: "IX_CalendarEvent_EmployeeId1",
                table: "CalendarEvent",
                column: "EmployeeId1");

            migrationBuilder.AddForeignKey(
                name: "FK_CalendarEvent_AspNetUsers_EmployeeId1",
                table: "CalendarEvent",
                column: "EmployeeId1",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
