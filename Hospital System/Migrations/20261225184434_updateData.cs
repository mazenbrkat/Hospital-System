using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hospital_System.Migrations;

/// <inheritdoc />
public partial class _20261225184434_updateData : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateData(
            table: "Doctors",
            keyColumn: "Id",
            keyValue: 2,
            column: "Name",
            value: "Mahmoud Ali");

        migrationBuilder.UpdateData(
            table: "Doctors",
            keyColumn: "Id",
            keyValue: 4,
            column: "Name",
            value: "Mina Ibrahim");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateData(
            table: "Doctors",
            keyColumn: "Id",
            keyValue: 2,
            column: "Name",
            value: "Sara Ali");

        migrationBuilder.UpdateData(
            table: "Doctors",
            keyColumn: "Id",
            keyValue: 4,
            column: "Name",
            value: "Mona Ibrahim");
    }
}
