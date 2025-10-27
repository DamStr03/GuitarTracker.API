using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GuitarTracker.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class LinkSessionToGoal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GoalId",
                table: "PracticeSessions",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PracticeSessions_GoalId",
                table: "PracticeSessions",
                column: "GoalId");

            migrationBuilder.AddForeignKey(
                name: "FK_PracticeSessions_Goals_GoalId",
                table: "PracticeSessions",
                column: "GoalId",
                principalTable: "Goals",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PracticeSessions_Goals_GoalId",
                table: "PracticeSessions");

            migrationBuilder.DropIndex(
                name: "IX_PracticeSessions_GoalId",
                table: "PracticeSessions");

            migrationBuilder.DropColumn(
                name: "GoalId",
                table: "PracticeSessions");
        }
    }
}
