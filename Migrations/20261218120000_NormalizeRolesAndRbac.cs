using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalMS.Migrations
{
    /// <inheritdoc />
    public partial class NormalizeRolesAndRbac : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Normalize legacy role names to the new RBAC role set.
            migrationBuilder.Sql("UPDATE Users SET Role = 'Lab Technician' WHERE Role = 'Lab Supervisor';");
            migrationBuilder.Sql("UPDATE Users SET Role = 'Receptionist' WHERE Role = 'Staff';");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE Users SET Role = 'Lab Supervisor' WHERE Role = 'Lab Technician';");
            migrationBuilder.Sql("UPDATE Users SET Role = 'Staff' WHERE Role = 'Receptionist';");
        }
    }
}
