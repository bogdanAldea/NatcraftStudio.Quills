using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NatcraftStudio.Catalog.Dal.Migrations
{
    /// <inheritdoc />
    public partial class FolderNameMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Name",
                schema: "CatalogDomain",
                table: "Folders",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Name",
                schema: "CatalogDomain",
                table: "Folders");
        }
    }
}
