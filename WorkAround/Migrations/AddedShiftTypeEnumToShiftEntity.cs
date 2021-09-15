using Microsoft.EntityFrameworkCore.Migrations;

namespace WorkAround.Migrations
{
    public partial class AddedShiftTypeEnumToShiftEntity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Type",
                table: "Shift",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "C8D8D84F-1D0C-4CC7-B208-EB2CBE13DD4E",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "f0e609b5-27d6-4ea2-a6d9-66e0b93b87d4", "AQAAAAEAACcQAAAAEEDE9YesYdSl4hI8JgvSNzWP9jZkkaSqeH4SxPexERIRI1W/CXRcFPjWq2KDmCV/yg==", "95bc8cf2-f590-4a6e-9871-44dded3d370f" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "D8D8D84F-1D0C-4CC7-B208-EB2CBE13DD4E",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "84d462ab-7c77-4ba0-aca5-6e3c674dd2d0", "AQAAAAEAACcQAAAAEAoWfJ9JnJkFd0d03BoL7Gk0AbSRFvOMUgOsCAdSCKzFHWXOSMlwliG5Y+sUNdRSpg==", "9d9ace96-9c44-4359-9198-4f0d120b7b7c" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "E8D8D84F-1D0C-4CC7-B208-EB2CBE13DD4E",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "e0ab04f6-55a7-4fbe-804a-e54d35ea0c38", "AQAAAAEAACcQAAAAEEoDDx1o7H0eyIKBfHs17+7PLbjVSB4Y9ueL0m4MOkL4j3hFKoOUdPYfp80+lhwuMQ==", "7cde0102-d1ef-41fb-b274-850d77d30811" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Type",
                table: "Shift");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "C8D8D84F-1D0C-4CC7-B208-EB2CBE13DD4E",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "413a8409-e2d5-4c6a-825d-f7df1acbce74", "AQAAAAEAACcQAAAAEO13rzNtnssXET6+mkHaayJ80uqC5KxS9nJrotrqQQGoEqxY5GaCbhPI87eyn9jFgQ==", "66664f9c-e513-4ef7-aabf-3dc99a29ac5a" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "D8D8D84F-1D0C-4CC7-B208-EB2CBE13DD4E",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "e35080bc-b104-4f06-9dea-da98ad99b914", "AQAAAAEAACcQAAAAELw9V3hhAgVF/GxXgWcH/38ilXhMCxl1LBnmSUx2JgabiNqCMF4E5oLQAlQFEwzmpQ==", "26badf20-28e9-47f6-b263-7c764efe0ebb" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "E8D8D84F-1D0C-4CC7-B208-EB2CBE13DD4E",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "eb688b61-df0d-4306-a2f6-e08b108080f0", "AQAAAAEAACcQAAAAEDNwG5zbJpMlXihstNtXMkxEuWEmjim/4mGQUo7d8kkf7qcg6DASJTdRJr0TX8c7Sw==", "42589fe2-3998-494c-947f-3022a5a00ba8" });
        }
    }
}
