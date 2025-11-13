using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NatcraftStudio.Game.Dal.Migrations
{
    /// <inheritdoc />
    public partial class CampaignTagsMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CampaignTags",
                schema: "GameDomain",
                columns: table => new
                {
                    OwnerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CampaignTags", x => new { x.OwnerId, x.Id });
                    table.ForeignKey(
                        name: "FK_CampaignTags_Campaigns_OwnerId",
                        column: x => x.OwnerId,
                        principalSchema: "GameDomain",
                        principalTable: "Campaigns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CampaignTags",
                schema: "GameDomain");
        }
    }
}
