using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NatcraftStudio.Catalog.Dal.Migrations
{
    /// <inheritdoc />
    public partial class TemplateSourceMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TemplateSources_AssetTemplates_AssetTemplateId",
                schema: "CatalogDomain",
                table: "TemplateSources");

            migrationBuilder.RenameColumn(
                name: "AssetTemplateId",
                schema: "CatalogDomain",
                table: "TemplateSources",
                newName: "TemplateId");

            migrationBuilder.AddForeignKey(
                name: "FK_TemplateSources_AssetTemplates_TemplateId",
                schema: "CatalogDomain",
                table: "TemplateSources",
                column: "TemplateId",
                principalSchema: "CatalogDomain",
                principalTable: "AssetTemplates",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TemplateSources_AssetTemplates_TemplateId",
                schema: "CatalogDomain",
                table: "TemplateSources");

            migrationBuilder.RenameColumn(
                name: "TemplateId",
                schema: "CatalogDomain",
                table: "TemplateSources",
                newName: "AssetTemplateId");

            migrationBuilder.AddForeignKey(
                name: "FK_TemplateSources_AssetTemplates_AssetTemplateId",
                schema: "CatalogDomain",
                table: "TemplateSources",
                column: "AssetTemplateId",
                principalSchema: "CatalogDomain",
                principalTable: "AssetTemplates",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
