using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GuitarTracker.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddGearItemTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "dateTime",
                table: "PracticeSessions",
                newName: "Date");

            migrationBuilder.RenameColumn(
                name: "DurationMinutes",
                table: "PracticeSessions",
                newName: "DurationInMinutes");

            migrationBuilder.CreateTable(
                name: "GearItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Brand = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Model = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OwnerId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GearItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GearItems_AspNetUsers_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GearItems_OwnerId",
                table: "GearItems",
                column: "OwnerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GearItems");

            migrationBuilder.RenameColumn(
                name: "DurationInMinutes",
                table: "PracticeSessions",
                newName: "DurationMinutes");

            migrationBuilder.RenameColumn(
                name: "Date",
                table: "PracticeSessions",
                newName: "dateTime");
        }
    }
}
