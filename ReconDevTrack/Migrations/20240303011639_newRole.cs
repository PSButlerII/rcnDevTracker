using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ReconDevTrack.Migrations
{
    /// <inheritdoc />
    public partial class newRole : Migration
    {
        private string SessionOwnerRoleId = Guid.NewGuid().ToString();
        private string ConcurrenyStamp = Guid.NewGuid().ToString();
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.Sql(@$"INSERT INTO [dbo].[AspNetRoles] ([Id],[Name],[NormalizedName],[ConcurrencyStamp])
        VALUES ('{SessionOwnerRoleId}', 'SessionOwner', 'SESSIONOWNER', '{ConcurrenyStamp}')");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                               table: "AspNetRoles",
                                              keyColumn: "Id",
                                                             keyValue: "SessionOwnerRoleId");

        }
    }
}
