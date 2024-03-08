using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ReconDevTrack.Migrations
{
    /// <inheritdoc />
    public partial class shopServicesTypeFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Name",
                table: "ShopServices",
                newName: "ServiceName");

            migrationBuilder.AlterColumn<decimal>(
                name: "Price",
                table: "ShopServices",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(float),
                oldType: "real");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ServiceName",
                table: "ShopServices",
                newName: "Name");

            migrationBuilder.AlterColumn<float>(
                name: "Price",
                table: "ShopServices",
                type: "real",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");
        }
    }
}
