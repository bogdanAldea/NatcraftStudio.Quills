using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NatcraftStudio.Quills.Dal.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "NatcraftStudio.Quills");

            migrationBuilder.CreateTable(
                name: "Campaigns",
                schema: "NatcraftStudio.Quills",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PictureUrl = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Campaigns", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CampaignProfiles",
                schema: "NatcraftStudio.Quills",
                columns: table => new
                {
                    CampaignId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Synopsis = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CampaignProfiles", x => x.CampaignId);
                    table.ForeignKey(
                        name: "FK_CampaignProfiles_Campaigns_CampaignId",
                        column: x => x.CampaignId,
                        principalSchema: "NatcraftStudio.Quills",
                        principalTable: "Campaigns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CampaignSettings",
                schema: "NatcraftStudio.Quills",
                columns: table => new
                {
                    CampaignId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Completion = table.Column<int>(type: "int", nullable: false),
                    Mode = table.Column<int>(type: "int", nullable: false),
                    Publication = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CampaignSettings", x => x.CampaignId);
                    table.ForeignKey(
                        name: "FK_CampaignSettings_Campaigns_CampaignId",
                        column: x => x.CampaignId,
                        principalSchema: "NatcraftStudio.Quills",
                        principalTable: "Campaigns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Invite",
                schema: "NatcraftStudio.Quills",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CampaignId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    SentToEmail = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Invite", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Invite_Campaigns_CampaignId",
                        column: x => x.CampaignId,
                        principalSchema: "NatcraftStudio.Quills",
                        principalTable: "Campaigns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CampaignTags",
                schema: "NatcraftStudio.Quills",
                columns: table => new
                {
                    CampaignProfileCampaignId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CampaignTags", x => new { x.CampaignProfileCampaignId, x.Id });
                    table.ForeignKey(
                        name: "FK_CampaignTags_CampaignProfiles_CampaignProfileCampaignId",
                        column: x => x.CampaignProfileCampaignId,
                        principalSchema: "NatcraftStudio.Quills",
                        principalTable: "CampaignProfiles",
                        principalColumn: "CampaignId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Invite_CampaignId",
                schema: "NatcraftStudio.Quills",
                table: "Invite",
                column: "CampaignId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CampaignSettings",
                schema: "NatcraftStudio.Quills");

            migrationBuilder.DropTable(
                name: "CampaignTags",
                schema: "NatcraftStudio.Quills");

            migrationBuilder.DropTable(
                name: "Invite",
                schema: "NatcraftStudio.Quills");

            migrationBuilder.DropTable(
                name: "CampaignProfiles",
                schema: "NatcraftStudio.Quills");

            migrationBuilder.DropTable(
                name: "Campaigns",
                schema: "NatcraftStudio.Quills");
        }
    }
}
