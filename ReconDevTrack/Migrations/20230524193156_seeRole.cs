using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ReconDevTrack.Migrations
{
    /// <inheritdoc />
    public partial class seeRole : Migration
    {
        private string ManagerRoleId = Guid.NewGuid().ToString();
   

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //SeedRolesSQL(migrationBuilder);
            //SeedRoles(migrationBuilder);
            //SeedUser(migrationBuilder);


        }

        private void SeedRolesSQL(MigrationBuilder migrationBuilder)
        {
            
            migrationBuilder.Sql(@$"INSERT INTO [dbo].[AspNetRoles] ([Id],[Name],[NormalizedName],[ConcurrencyStamp])
            VALUES ('{ManagerRoleId}', 'Manager', 'MANAGER', null);");
        
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
