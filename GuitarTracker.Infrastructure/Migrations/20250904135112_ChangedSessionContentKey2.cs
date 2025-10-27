using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GuitarTracker.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ChangedSessionContentKey2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SessionContents_Exercises_ExerciseId",
                table: "SessionContents");

            migrationBuilder.DropForeignKey(
                name: "FK_SessionContents_Songs_SongId",
                table: "SessionContents");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SessionContents",
                table: "SessionContents");

            migrationBuilder.AlterColumn<int>(
                name: "ExerciseId",
                table: "SessionContents",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "SongId",
                table: "SessionContents",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "SessionContents",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SessionContents",
                table: "SessionContents",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_SessionContents_PracticeSessionId",
                table: "SessionContents",
                column: "PracticeSessionId");

            migrationBuilder.AddForeignKey(
                name: "FK_SessionContents_Exercises_ExerciseId",
                table: "SessionContents",
                column: "ExerciseId",
                principalTable: "Exercises",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SessionContents_Songs_SongId",
                table: "SessionContents",
                column: "SongId",
                principalTable: "Songs",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SessionContents_Exercises_ExerciseId",
                table: "SessionContents");

            migrationBuilder.DropForeignKey(
                name: "FK_SessionContents_Songs_SongId",
                table: "SessionContents");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SessionContents",
                table: "SessionContents");

            migrationBuilder.DropIndex(
                name: "IX_SessionContents_PracticeSessionId",
                table: "SessionContents");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "SessionContents");

            migrationBuilder.AlterColumn<int>(
                name: "SongId",
                table: "SessionContents",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ExerciseId",
                table: "SessionContents",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_SessionContents",
                table: "SessionContents",
                columns: new[] { "PracticeSessionId", "SongId", "ExerciseId" });

            migrationBuilder.AddForeignKey(
                name: "FK_SessionContents_Exercises_ExerciseId",
                table: "SessionContents",
                column: "ExerciseId",
                principalTable: "Exercises",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SessionContents_Songs_SongId",
                table: "SessionContents",
                column: "SongId",
                principalTable: "Songs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
