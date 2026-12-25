using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Hospital_System.Migrations;

/// <inheritdoc />
public partial class _20261225182727_init : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Doctors",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Specialization = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Image = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Doctors", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Appointments",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                PatientName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                DoctorId = table.Column<int>(type: "int", nullable: false),
                AppointmentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                AppointmentTime = table.Column<TimeSpan>(type: "time", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Appointments", x => x.Id);
                table.ForeignKey(
                    name: "FK_Appointments_Doctors_DoctorId",
                    column: x => x.DoctorId,
                    principalTable: "Doctors",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            table: "Doctors",
            columns: new[] { "Id", "Image", "Name", "Specialization" },
            values: new object[,]
            {
                { 1, "doctor1.jpg", "Ahmed Mohamed", "Cardiology" },
                { 2, "doctor2.jpg", "Sara Ali", "Dermatology" },
                { 3, "doctor3.jpg", "Omar Hassan", "Pediatrics" },
                { 4, "doctor4.jpg", "Mona Ibrahim", "Neurology" },
                { 5, "doctor5.jpg", "Khaled Mostafa", "Orthopedics" }
            });

        migrationBuilder.InsertData(
            table: "Appointments",
            columns: new[] { "Id", "AppointmentDate", "AppointmentTime", "DoctorId", "PatientName" },
            values: new object[,]
            {
                { 1, new DateTime(2026, 12, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 10, 0, 0, 0), 1, "Mohamed Ali" },
                { 2, new DateTime(2026, 12, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 11, 30, 0, 0), 2, "Ahmed Samir" },
                { 3, new DateTime(2026, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 12, 0, 0, 0), 3, "Mariam Hassan" },
                { 4, new DateTime(2026, 12, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 14, 0, 0, 0), 4, "Nour Mohamed" },
                { 5, new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 16, 0, 0, 0), 5, "Ali Ibrahim" }
            });

        migrationBuilder.CreateIndex(
            name: "IX_Appointments_DoctorId",
            table: "Appointments",
            column: "DoctorId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Appointments");

        migrationBuilder.DropTable(
            name: "Doctors");
    }
}
