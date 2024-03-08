using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ReconDevTrack.Migrations
{
    /// <inheritdoc />
    public partial class tsatwo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Step 2: Add the new RoomStateId column to chatrooms and set it as nullable
      /*      migrationBuilder.AddColumn<Guid?>(
                name: "RoomStateId",
                table: "chatrooms",
                type: "uniqueidentifier",
                nullable: true);*/

            migrationBuilder.AddColumn<String>(
                name: "Room",
                table: "chatrooms",
                type: "INT",
                nullable:true);

   /*         migrationBuilder.CreateIndex(
                name: "IX_chatrooms_RoomStateId",
                table: "chatrooms",
                column: "RoomStateId");*/

  /*          // Step 3: Create the foreign key relationship
            migrationBuilder.AddForeignKey(
                name: "FK_chatrooms_RoomStates_RoomStateId",
                table: "chatrooms",
                column: "RoomStateId",
                principalTable: "RoomStates",
                principalColumn: "RoomStateId",
                onDelete: ReferentialAction.Cascade);*/
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
