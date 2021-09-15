using Microsoft.EntityFrameworkCore.Migrations;

namespace WorkAround.Migrations
{
    public partial class AddedRoleTypeEnumToEmployeeEntity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Role",
                table: "AspNetUsers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "C8D8D84F-1D0C-4CC7-B208-EB2CBE13DD4E",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "0bea8e4d-fb2f-4e69-8faa-19091612d4fe", "AQAAAAEAACcQAAAAEI9lQ3Jtzux1VpbHblmW0pgvUYzdJHWCo2cmpRKWzloCMq9Ug0WJvjUjyTx8F2GrzQ==", "e690c72f-8c81-4b35-bcd9-625ed496f0dc" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "D8D8D84F-1D0C-4CC7-B208-EB2CBE13DD4E",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "62a1048a-a215-43fc-9d68-97fbe90d92f0", "AQAAAAEAACcQAAAAEBZL2dhMgTIz+SrbQ1qc7pNSv4TVnZRBAuzbm1hi4y64oLiaZqW3PS4Ws5ecqBdCtQ==", "0fa1637d-a623-46ec-8a88-08b344503704" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "E8D8D84F-1D0C-4CC7-B208-EB2CBE13DD4E",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "8f70ae9f-3575-40a2-b7de-be59afeec51b", "AQAAAAEAACcQAAAAECSKcOnvUvZxf+8KHV9riJ015Z/hjbXLxKxBrdqJsoxnDWGgmeEufoAvHVgNv2Ft2g==", "ace78ba4-b8bf-41ee-a7ed-58afe7232613" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Role",
                table: "AspNetUsers");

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
    }
}
