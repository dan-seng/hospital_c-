using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalMS.Migrations;

/// <inheritdoc />
public partial class _20261202135626_AddHospitalModules : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Doctors",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                FullName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                Specialization = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                Phone = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                Email = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                DepartmentId = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Doctors", x => x.Id);
                table.ForeignKey(
                    name: "FK_Doctors_Departments_DepartmentId",
                    column: x => x.DepartmentId,
                    principalTable: "Departments",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Patients",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                FullName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                DateOfBirth = table.Column<DateTime>(type: "TEXT", nullable: false),
                Gender = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                Phone = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                Email = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                Address = table.Column<string>(type: "TEXT", maxLength: 255, nullable: true),
                BloodGroup = table.Column<string>(type: "TEXT", maxLength: 10, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Patients", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Admissions",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                PatientId = table.Column<int>(type: "INTEGER", nullable: false),
                DoctorId = table.Column<int>(type: "INTEGER", nullable: true),
                AdmissionDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                DischargeDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                WardRoom = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                Diagnosis = table.Column<string>(type: "TEXT", maxLength: 255, nullable: true),
                Status = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Admissions", x => x.Id);
                table.ForeignKey(
                    name: "FK_Admissions_Doctors_DoctorId",
                    column: x => x.DoctorId,
                    principalTable: "Doctors",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_Admissions_Patients_PatientId",
                    column: x => x.PatientId,
                    principalTable: "Patients",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Appointments",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                PatientId = table.Column<int>(type: "INTEGER", nullable: false),
                DoctorId = table.Column<int>(type: "INTEGER", nullable: false),
                AppointmentDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                Status = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                Reason = table.Column<string>(type: "TEXT", maxLength: 255, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Appointments", x => x.Id);
                table.ForeignKey(
                    name: "FK_Appointments_Doctors_DoctorId",
                    column: x => x.DoctorId,
                    principalTable: "Doctors",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Appointments_Patients_PatientId",
                    column: x => x.PatientId,
                    principalTable: "Patients",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Payments",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                PatientId = table.Column<int>(type: "INTEGER", nullable: false),
                AdmissionId = table.Column<int>(type: "INTEGER", nullable: true),
                ServiceDescription = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                AmountPaid = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                PaymentDate = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Payments", x => x.Id);
                table.ForeignKey(
                    name: "FK_Payments_Admissions_AdmissionId",
                    column: x => x.AdmissionId,
                    principalTable: "Admissions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_Payments_Patients_PatientId",
                    column: x => x.PatientId,
                    principalTable: "Patients",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Admissions_DoctorId",
            table: "Admissions",
            column: "DoctorId");

        migrationBuilder.CreateIndex(
            name: "IX_Admissions_PatientId",
            table: "Admissions",
            column: "PatientId");

        migrationBuilder.CreateIndex(
            name: "IX_Appointments_DoctorId",
            table: "Appointments",
            column: "DoctorId");

        migrationBuilder.CreateIndex(
            name: "IX_Appointments_PatientId",
            table: "Appointments",
            column: "PatientId");

        migrationBuilder.CreateIndex(
            name: "IX_Doctors_DepartmentId",
            table: "Doctors",
            column: "DepartmentId");

        migrationBuilder.CreateIndex(
            name: "IX_Payments_AdmissionId",
            table: "Payments",
            column: "AdmissionId");

        migrationBuilder.CreateIndex(
            name: "IX_Payments_PatientId",
            table: "Payments",
            column: "PatientId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Appointments");

        migrationBuilder.DropTable(
            name: "Payments");

        migrationBuilder.DropTable(
            name: "Admissions");

        migrationBuilder.DropTable(
            name: "Doctors");

        migrationBuilder.DropTable(
            name: "Patients");
    }
}
