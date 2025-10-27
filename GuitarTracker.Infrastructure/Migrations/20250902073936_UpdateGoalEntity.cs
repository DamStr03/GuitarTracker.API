using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GuitarTracker.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateGoalEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsCompleted",
                table: "Goals",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsCompleted",
                table: "Goals");
        }
    }
}
