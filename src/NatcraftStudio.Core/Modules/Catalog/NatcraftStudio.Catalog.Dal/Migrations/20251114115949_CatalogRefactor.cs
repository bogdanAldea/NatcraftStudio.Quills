using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NatcraftStudio.Catalog.Dal.Migrations
{
    /// <inheritdoc />
    public partial class CatalogRefactor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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
                name: "Folders",
                schema: "CatalogDomain");

            migrationBuilder.RenameColumn(
                name: "PublicationCode",
                schema: "CatalogDomain",
                table: "Libraries",
                newName: "LibraryPublicationCode");

            migrationBuilder.RenameColumn(
                name: "PrivacyCode",
                schema: "CatalogDomain",
                table: "Libraries",
                newName: "LibraryPrivacyCode");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                schema: "CatalogDomain",
                table: "Assets",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PictureUrl",
                schema: "CatalogDomain",
                table: "Assets",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "PublicationCode",
                schema: "CatalogDomain",
                table: "Assets",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "LibraryPermissions",
                schema: "CatalogDomain",
                columns: table => new
                {
                    LibraryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PermissionCode = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LibraryPermissions", x => new { x.LibraryId, x.Id });
                    table.ForeignKey(
                        name: "FK_LibraryPermissions_Libraries_LibraryId",
                        column: x => x.LibraryId,
                        principalSchema: "CatalogDomain",
                        principalTable: "Libraries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LibraryPermissions",
                schema: "CatalogDomain");

            migrationBuilder.DropColumn(
                name: "Name",
                schema: "CatalogDomain",
                table: "Assets");

            migrationBuilder.DropColumn(
                name: "PictureUrl",
                schema: "CatalogDomain",
                table: "Assets");

            migrationBuilder.DropColumn(
                name: "PublicationCode",
                schema: "CatalogDomain",
                table: "Assets");

            migrationBuilder.RenameColumn(
                name: "LibraryPublicationCode",
                schema: "CatalogDomain",
                table: "Libraries",
                newName: "PublicationCode");

            migrationBuilder.RenameColumn(
                name: "LibraryPrivacyCode",
                schema: "CatalogDomain",
                table: "Libraries",
                newName: "PrivacyCode");

            migrationBuilder.CreateTable(
                name: "AssetProperty",
                schema: "CatalogDomain",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssetTemplateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsRequired = table.Column<bool>(type: "bit", nullable: false),
                    MultiplicityCode = table.Column<int>(type: "int", nullable: false),
                    PropertyDefinitionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetProperty", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Folders",
                schema: "CatalogDomain",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LibraryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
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
                name: "PropertyDefinitions",
                schema: "CatalogDomain",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DefinedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EditorCode = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PropertyAction = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyDefinitions", x => x.Id);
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
    }
}
