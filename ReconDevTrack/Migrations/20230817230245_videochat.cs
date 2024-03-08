using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ReconDevTrack.Migrations
{
    /// <inheritdoc />
    public partial class videochat : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Step 1: Create the RoomStates table without any foreign key relationship to chatrooms
           /* migrationBuilder.CreateTable(
                name: "RoomStates",
                columns: table => new
                {
                    RoomStateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Room = table.Column<int>(type: "int", nullable: false),
                    IsRoomInUse = table.Column<bool>(type: "bit", nullable: false),
                    SessionOwnerId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoomStates", x => x.RoomStateId);
                    table.ForeignKey(
                        name: "FK_RoomStates_AspNetUsers_SessionOwnerId",
                        column: x => x.SessionOwnerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });*/

            // Step 2: Add the new RoomStateId column to chatrooms and set it as nullable
            migrationBuilder.AddColumn<Guid?>(
                name: "RoomStateId",
                table: "chatrooms",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_chatrooms_RoomStateId",
                table: "chatrooms",
                column: "RoomStateId");

            // Step 3: Create the foreign key relationship
            migrationBuilder.AddForeignKey(
                name: "FK_chatrooms_RoomStates_RoomStateId",
                table: "chatrooms",
                column: "RoomStateId",
                principalTable: "RoomStates",
                principalColumn: "RoomStateId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // ... (Your Down migration remains the same)
        }

    }
}
