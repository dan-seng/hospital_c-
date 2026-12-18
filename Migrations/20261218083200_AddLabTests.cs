using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalMS.Migrations;

/// <inheritdoc />
public partial class _20261218083200_AddLabTests : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "LabTests",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                PatientId = table.Column<int>(type: "INTEGER", nullable: false),
                RequestedByDoctorId = table.Column<int>(type: "INTEGER", nullable: true),
                TestName = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                Category = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                Status = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                ResultSummary = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                Notes = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                RequestedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                CompletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_LabTests", x => x.Id);
                table.ForeignKey(
                    name: "FK_LabTests_Doctors_RequestedByDoctorId",
                    column: x => x.RequestedByDoctorId,
                    principalTable: "Doctors",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_LabTests_Patients_PatientId",
                    column: x => x.PatientId,
                    principalTable: "Patients",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_LabTests_PatientId",
            table: "LabTests",
            column: "PatientId");

        migrationBuilder.CreateIndex(
            name: "IX_LabTests_RequestedByDoctorId",
            table: "LabTests",
            column: "RequestedByDoctorId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "LabTests");
    }
}
