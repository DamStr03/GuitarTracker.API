using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GuitarTracker.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddVideoUrlPracticeSession : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "VideoUrl",
                table: "PracticeSessions",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "VideoUrl",
                table: "PracticeSessions");
        }
    }
}
