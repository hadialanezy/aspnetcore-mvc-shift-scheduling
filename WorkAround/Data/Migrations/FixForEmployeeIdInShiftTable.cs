using Microsoft.EntityFrameworkCore.Migrations;

namespace WorkAround.Data.Migrations
{
    public partial class FixForEmployeeIdInShiftTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Shift_AspNetUsers_EmployeeId1",
                table: "Shift");

            migrationBuilder.DropIndex(
                name: "IX_Shift_EmployeeId1",
                table: "Shift");

            migrationBuilder.DropColumn(
                name: "EmployeeId1",
                table: "Shift");

            migrationBuilder.AlterColumn<string>(
                name: "EmployeeId",
                table: "Shift",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Shift_EmployeeId",
                table: "Shift",
                column: "EmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Shift_AspNetUsers_EmployeeId",
                table: "Shift",
                column: "EmployeeId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Shift_AspNetUsers_EmployeeId",
                table: "Shift");

            migrationBuilder.DropIndex(
                name: "IX_Shift_EmployeeId",
                table: "Shift");

            migrationBuilder.AlterColumn<int>(
                name: "EmployeeId",
                table: "Shift",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeId1",
                table: "Shift",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Shift_EmployeeId1",
                table: "Shift",
                column: "EmployeeId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Shift_AspNetUsers_EmployeeId1",
                table: "Shift",
                column: "EmployeeId1",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
