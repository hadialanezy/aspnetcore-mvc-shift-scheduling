using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace WorkAround.Migrations
{
    public partial class addedMoreShifts : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "C8D8D84F-1D0C-4CC7-B208-EB2CBE13DD4E",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "46205d7f-a0a0-4ea7-9714-0f393842869c", "AQAAAAEAACcQAAAAEGSqEHCRQzwbAH5Hs6l7I83ApsvD6BlSS0VzePQCS/Chf9hZbxcxC5ZcJ1bnGb/dhw==", "d2a7c1b0-a845-423f-8cd6-7e751af9dbf0" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "D8D8D84F-1D0C-4CC7-B208-EB2CBE13DD4E",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "b4707bfa-5df0-48cd-8865-17cfdb1c6fcf", "AQAAAAEAACcQAAAAEAi6yMKvohtOg5WNCIyl1zIP+GzpWFPBX+8jUef9Egdjw5RIy08uSvCWUSKvHMnOOA==", "08ae92bb-252a-4669-abd9-99d2109a64cc" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "E8D8D84F-1D0C-4CC7-B208-EB2CBE13DD4E",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "Role", "SecurityStamp" },
                values: new object[] { "2710184f-2f14-4366-9b03-a04f1b1dcad8", "AQAAAAEAACcQAAAAEP2DDLe+yN4ANBmf3eb8IZ7LFC6iExmJm4XXez24v24QP8bSdQnXtpVTyBcBZJeE3g==", 2, "9a4f2f62-5a95-4912-9628-13338d55b73e" });

            migrationBuilder.InsertData(
                table: "Shift",
                columns: new[] { "Id", "EmployeeId", "EndDate", "PreviouslyTaken", "StartDate", "Type", "WorkspaceId" },
                values: new object[,]
                {
                    { 5, null, new DateTime(2021, 9, 29, 16, 0, 0, 0, DateTimeKind.Unspecified), false, new DateTime(2021, 9, 29, 8, 0, 0, 0, DateTimeKind.Unspecified), 0, 1 },
                    { 6, null, new DateTime(2021, 10, 1, 23, 0, 0, 0, DateTimeKind.Unspecified), false, new DateTime(2021, 10, 1, 15, 0, 0, 0, DateTimeKind.Unspecified), 2, 1 },
                    { 7, null, new DateTime(2021, 9, 28, 23, 0, 0, 0, DateTimeKind.Unspecified), false, new DateTime(2021, 9, 28, 15, 0, 0, 0, DateTimeKind.Unspecified), 2, 1 },
                    { 8, null, new DateTime(2021, 9, 30, 16, 0, 0, 0, DateTimeKind.Unspecified), false, new DateTime(2021, 9, 30, 8, 0, 0, 0, DateTimeKind.Unspecified), 0, 1 }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Shift",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Shift",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Shift",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Shift",
                keyColumn: "Id",
                keyValue: 8);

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
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "Role", "SecurityStamp" },
                values: new object[] { "699cedcf-6202-4dbb-871d-2b8beee44924", "AQAAAAEAACcQAAAAEPaj+43zo1WmQnd2yq3D9o7WViBVK4/z0OdQseulk+SH1Ue4B7z2mTcy9esFZolTXA==", 0, "514cad3a-3e5d-45cd-bd09-3150cca3a61b" });
        }
    }
}
