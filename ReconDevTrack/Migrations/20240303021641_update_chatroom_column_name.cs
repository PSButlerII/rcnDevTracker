using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ReconDevTrack.Migrations
{
    /// <inheritdoc />
    public partial class update_chatroom_column_name : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_chatrooms_AspNetUsers_LastnameId",
                table: "chatrooms");

            migrationBuilder.RenameColumn(
                name: "LastnameId",
                table: "chatrooms",
                newName: "ConnectedUserId");

            migrationBuilder.RenameIndex(
                name: "IX_chatrooms_LastnameId",
                table: "chatrooms",
                newName: "IX_chatrooms_ConnectedUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_chatrooms_AspNetUsers_ConnectedUserId",
                table: "chatrooms",
                column: "ConnectedUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_chatrooms_AspNetUsers_ConnectedUserId",
                table: "chatrooms");

            migrationBuilder.RenameColumn(
                name: "ConnectedUserId",
                table: "chatrooms",
                newName: "LastnameId");

            migrationBuilder.RenameIndex(
                name: "IX_chatrooms_ConnectedUserId",
                table: "chatrooms",
                newName: "IX_chatrooms_LastnameId");

            migrationBuilder.AddForeignKey(
                name: "FK_chatrooms_AspNetUsers_LastnameId",
                table: "chatrooms",
                column: "LastnameId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }
    }
}
