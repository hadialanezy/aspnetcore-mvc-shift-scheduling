using Microsoft.EntityFrameworkCore.Migrations;

namespace WorkAround.Migrations
{
    public partial class PreviouslyTakenAddedToShift : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "PreviouslyTaken",
                table: "Shift",
                type: "bit",
                nullable: false,
                defaultValue: false);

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
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PreviouslyTaken",
                table: "Shift");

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
    }
}
