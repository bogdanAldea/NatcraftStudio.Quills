using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NatcraftStudio.Catalog.Dal.Migrations
{
    /// <inheritdoc />
    public partial class AssetTemplateMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssetProperty_AssetDefinitions_AssetDefinitionId",
                schema: "CatalogDomain",
                table: "AssetProperty");

            migrationBuilder.DropIndex(
                name: "IX_AssetProperty_AssetDefinitionId",
                schema: "CatalogDomain",
                table: "AssetProperty");

            migrationBuilder.DropColumn(
                name: "AssetDefinitionId",
                schema: "CatalogDomain",
                table: "PropertyDefinitions");

            migrationBuilder.RenameColumn(
                name: "AssetDefinitionId",
                schema: "CatalogDomain",
                table: "AssetProperty",
                newName: "AssetTemplateId");

            migrationBuilder.AddColumn<int>(
                name: "ActivityCode",
                schema: "CatalogDomain",
                table: "Libraries",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "AssetTemplateId",
                schema: "CatalogDomain",
                table: "Assets",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "AssetTemplates",
                schema: "CatalogDomain",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssetDefinitionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetTemplates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TemplateSources",
                schema: "CatalogDomain",
                columns: table => new
                {
                    AssetTemplateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedByName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TemplateSources", x => x.AssetTemplateId);
                    table.ForeignKey(
                        name: "FK_TemplateSources_AssetTemplates_AssetTemplateId",
                        column: x => x.AssetTemplateId,
                        principalSchema: "CatalogDomain",
                        principalTable: "AssetTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TemplateSources",
                schema: "CatalogDomain");

            migrationBuilder.DropTable(
                name: "AssetTemplates",
                schema: "CatalogDomain");

            migrationBuilder.DropColumn(
                name: "ActivityCode",
                schema: "CatalogDomain",
                table: "Libraries");

            migrationBuilder.DropColumn(
                name: "AssetTemplateId",
                schema: "CatalogDomain",
                table: "Assets");

            migrationBuilder.RenameColumn(
                name: "AssetTemplateId",
                schema: "CatalogDomain",
                table: "AssetProperty",
                newName: "AssetDefinitionId");

            migrationBuilder.AddColumn<Guid>(
                name: "AssetDefinitionId",
                schema: "CatalogDomain",
                table: "PropertyDefinitions",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_AssetProperty_AssetDefinitionId",
                schema: "CatalogDomain",
                table: "AssetProperty",
                column: "AssetDefinitionId");

            migrationBuilder.AddForeignKey(
                name: "FK_AssetProperty_AssetDefinitions_AssetDefinitionId",
                schema: "CatalogDomain",
                table: "AssetProperty",
                column: "AssetDefinitionId",
                principalSchema: "CatalogDomain",
                principalTable: "AssetDefinitions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
