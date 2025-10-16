using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NatcraftStudio.Catalog.Dal.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "CatalogDomain");

            migrationBuilder.CreateTable(
                name: "AssetDefinitions",
                schema: "CatalogDomain",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CampaignId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssetCode = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetDefinitions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Assets",
                schema: "CatalogDomain",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LibraryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssetDefinitionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Assets", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Libraries",
                schema: "CatalogDomain",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CampaignId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PrivacyCode = table.Column<int>(type: "int", nullable: false),
                    PublicationCode = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Libraries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PropertyDefinitions",
                schema: "CatalogDomain",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DefinedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EditorCode = table.Column<int>(type: "int", nullable: false),
                    PropertyAction = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyDefinitions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AssetProperty",
                schema: "CatalogDomain",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssetDefinitionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PropertyDefinitionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MultiplicityCode = table.Column<int>(type: "int", nullable: false),
                    IsRequired = table.Column<bool>(type: "bit", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetProperty", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssetProperty_AssetDefinitions_AssetDefinitionId",
                        column: x => x.AssetDefinitionId,
                        principalSchema: "CatalogDomain",
                        principalTable: "AssetDefinitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PropertyValues",
                schema: "CatalogDomain",
                columns: table => new
                {
                    AssetId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssetDefinitionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PropertyDefinitionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyValues", x => new { x.AssetId, x.Id });
                    table.ForeignKey(
                        name: "FK_PropertyValues_Assets_AssetId",
                        column: x => x.AssetId,
                        principalSchema: "CatalogDomain",
                        principalTable: "Assets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Folders",
                schema: "CatalogDomain",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LibraryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Folders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Folders_Libraries_LibraryId",
                        column: x => x.LibraryId,
                        principalSchema: "CatalogDomain",
                        principalTable: "Libraries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FolderItems",
                schema: "CatalogDomain",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FolderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FolderItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FolderItems_Folders_FolderId",
                        column: x => x.FolderId,
                        principalSchema: "CatalogDomain",
                        principalTable: "Folders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FolderPermissions",
                schema: "CatalogDomain",
                columns: table => new
                {
                    FolderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PermissionCode = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FolderPermissions", x => new { x.FolderId, x.Id });
                    table.ForeignKey(
                        name: "FK_FolderPermissions_Folders_FolderId",
                        column: x => x.FolderId,
                        principalSchema: "CatalogDomain",
                        principalTable: "Folders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AssetProperty_AssetDefinitionId",
                schema: "CatalogDomain",
                table: "AssetProperty",
                column: "AssetDefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_FolderItems_FolderId",
                schema: "CatalogDomain",
                table: "FolderItems",
                column: "FolderId");

            migrationBuilder.CreateIndex(
                name: "IX_Folders_LibraryId",
                schema: "CatalogDomain",
                table: "Folders",
                column: "LibraryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AssetProperty",
                schema: "CatalogDomain");

            migrationBuilder.DropTable(
                name: "FolderItems",
                schema: "CatalogDomain");

            migrationBuilder.DropTable(
                name: "FolderPermissions",
                schema: "CatalogDomain");

            migrationBuilder.DropTable(
                name: "PropertyDefinitions",
                schema: "CatalogDomain");

            migrationBuilder.DropTable(
                name: "PropertyValues",
                schema: "CatalogDomain");

            migrationBuilder.DropTable(
                name: "AssetDefinitions",
                schema: "CatalogDomain");

            migrationBuilder.DropTable(
                name: "Folders",
                schema: "CatalogDomain");

            migrationBuilder.DropTable(
                name: "Assets",
                schema: "CatalogDomain");

            migrationBuilder.DropTable(
                name: "Libraries",
                schema: "CatalogDomain");
        }
    }
}
