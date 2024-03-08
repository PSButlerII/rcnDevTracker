using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ReconDevTrack.Migrations
{
    /// <inheritdoc />
    public partial class addRoles : Migration
    {
        private string DevRoleId = Guid.NewGuid().ToString();
        private string TesterRoleId = Guid.NewGuid().ToString();
        private string ResearchTechRoleId = Guid.NewGuid().ToString();
        private string ManagerRoleId = Guid.NewGuid().ToString();
        private string AdminRoleId = Guid.NewGuid().ToString();
        private string UserRoleId = Guid.NewGuid().ToString();

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
         /*   migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { "c073f42c-79e8-41a6-a5d7-0ed41ae7aca0", "df8961da-91f7-4729-a4aa-312b6fcd7c8f", "User", "USER" });*/

/*            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { "a85197de-2346-492e-861e-08b0370b485f", "27e54b6b-7578-4229-8a3e-7a5a5651df3b", "Admin", "ADMIN" });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { "FA307A77-8548-4FDC-8952-4B1782E21870", "8D0B7B44-B2D7-4079-869D-E98F0CE56DE8", "Manager", "MANAGER" });*/

            migrationBuilder.Sql(@$"INSERT INTO [dbo].[AspNetRoles] ([Id],[Name],[NormalizedName],[ConcurrencyStamp])
        VALUES ('{DevRoleId}', 'Developer', 'DEVELOPER', '9D7908A5-1C19-4E53-A617-0BAC7344C996')");

            migrationBuilder.Sql(@$"INSERT INTO [dbo].[AspNetRoles] ([Id],[Name],[NormalizedName],[ConcurrencyStamp])
        VALUES ('{TesterRoleId}', 'Tester', 'TESTER', '8A960E78-5A30-4E40-91B3-3B71278FB556')");

            migrationBuilder.Sql(@$"INSERT INTO [dbo].[AspNetRoles] ([Id],[Name],[NormalizedName],[ConcurrencyStamp])
        VALUES ('{ResearchTechRoleId}', 'ResearchTechnician', 'RESEARCHTECHNICIAN', null)");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "a85197de-2346-492e-861e-08b0370b485f");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "c073f42c-79e8-41a6-a5d7-0ed41ae7aca0");
        }
    }
}
