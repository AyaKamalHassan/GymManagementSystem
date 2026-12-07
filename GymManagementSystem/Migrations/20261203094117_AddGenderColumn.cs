using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddGenderColumn : Migration
    {
        /// <inheritdoc />
        /// 
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Gener",
                table: "Trainers",
                newName: "Gender");

            migrationBuilder.RenameColumn(
                name: "Gener",
                table: "Members",
                newName: "Gender");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Gender",
                table: "Trainers",
                newName: "Gener");

            migrationBuilder.RenameColumn(
                name: "Gender",
                table: "Members",
                newName: "Gener");
        }
    }
}
