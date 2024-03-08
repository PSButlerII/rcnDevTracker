using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ReconDevTrack.Migrations
{
    /// <inheritdoc />
    public partial class videochat2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MaxUsers",
                table: "RoomStates",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "NumberOfUsers",
                table: "RoomStates",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaxUsers",
                table: "RoomStates");

            migrationBuilder.DropColumn(
                name: "NumberOfUsers",
                table: "RoomStates");
        }
    }
}
