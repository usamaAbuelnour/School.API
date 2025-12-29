using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace School.API.Migrations.SchoolAuthDb
{
    /// <inheritdoc />
    public partial class AddSuperAdminRole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { "d970b1bf-6488-4bde-8900-3e4ea90d0100", "d970b1bf-6488-4bde-8900-3e4ea90d0100", "SuperAdmin", "SUPERADMIN" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "d970b1bf-6488-4bde-8900-3e4ea90d0100");
        }
    }
}
