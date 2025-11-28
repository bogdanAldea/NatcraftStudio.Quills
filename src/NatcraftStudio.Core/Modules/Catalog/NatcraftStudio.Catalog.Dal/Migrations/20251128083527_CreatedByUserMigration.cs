using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NatcraftStudio.Catalog.Dal.Migrations
{
    /// <inheritdoc />
    public partial class CreatedByUserMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatedByUser",
                schema: "CatalogDomain",
                table: "Libraries",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "AssetTags",
                schema: "CatalogDomain",
                columns: table => new
                {
                    OwnerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetTags", x => new { x.OwnerId, x.Id });
                    table.ForeignKey(
                        name: "FK_AssetTags_Assets_OwnerId",
                        column: x => x.OwnerId,
                        principalSchema: "CatalogDomain",
                        principalTable: "Assets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AssetTags",
                schema: "CatalogDomain");

            migrationBuilder.DropColumn(
                name: "CreatedByUser",
                schema: "CatalogDomain",
                table: "Libraries");
        }
    }
}
