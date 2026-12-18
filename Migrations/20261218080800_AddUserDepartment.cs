using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalMS.Migrations;

/// <inheritdoc />
public partial class _20261218080800_AddUserDepartment : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "DepartmentId",
            table: "Users",
            type: "INTEGER",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Users_DepartmentId",
            table: "Users",
            column: "DepartmentId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Users_DepartmentId",
            table: "Users");

        migrationBuilder.DropColumn(
            name: "DepartmentId",
            table: "Users");
    }
}
