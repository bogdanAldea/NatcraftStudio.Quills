using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NatcraftStudio.Catalog.Dal.Migrations
{
    /// <inheritdoc />
    public partial class AssetArchivePropMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsArchived",
                schema: "CatalogDomain",
                table: "Assets",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsArchived",
                schema: "CatalogDomain",
                table: "Assets");
        }
    }
}
