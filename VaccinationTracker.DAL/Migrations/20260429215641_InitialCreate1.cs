using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VaccinationTracker.DAL.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BatchNumber",
                table: "VaccinationRecords",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GivenBy",
                table: "VaccinationRecords",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "VaccinationRecords",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BatchNumber",
                table: "VaccinationRecords");

            migrationBuilder.DropColumn(
                name: "GivenBy",
                table: "VaccinationRecords");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "VaccinationRecords");
        }
    }
}
