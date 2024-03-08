using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ReconDevTrack.Migrations
{
    /// <inheritdoc />
    public partial class updateProjectlistAndShopServicesAdd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ServiceType",
                table: "ShopServices",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "ServiceId",
                table: "ProjectLists",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProjectLists_ServiceId",
                table: "ProjectLists",
                column: "ServiceId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProjectLists_ShopServices_ServiceId",
                table: "ProjectLists",
                column: "ServiceId",
                principalTable: "ShopServices",
                principalColumn: "ShopServiceId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProjectLists_ShopServices_ServiceId",
                table: "ProjectLists");

            migrationBuilder.DropIndex(
                name: "IX_ProjectLists_ServiceId",
                table: "ProjectLists");

            migrationBuilder.DropColumn(
                name: "ServiceType",
                table: "ShopServices");

            migrationBuilder.DropColumn(
                name: "ServiceId",
                table: "ProjectLists");
        }
    }
}
