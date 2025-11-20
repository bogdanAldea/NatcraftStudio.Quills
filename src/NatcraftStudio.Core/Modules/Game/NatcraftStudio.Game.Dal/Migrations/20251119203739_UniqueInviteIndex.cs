using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NatcraftStudio.Game.Dal.Migrations
{
    /// <inheritdoc />
    public partial class UniqueInviteIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Invites_InvitedPersonEmail",
                schema: "GameDomain",
                table: "Invites");

            migrationBuilder.CreateIndex(
                name: "IX_Invites_Id_CampaignId_InvitedPersonEmail",
                schema: "GameDomain",
                table: "Invites",
                columns: new[] { "Id", "CampaignId", "InvitedPersonEmail" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Invites_Id_CampaignId_InvitedPersonEmail",
                schema: "GameDomain",
                table: "Invites");

            migrationBuilder.CreateIndex(
                name: "IX_Invites_InvitedPersonEmail",
                schema: "GameDomain",
                table: "Invites",
                column: "InvitedPersonEmail",
                unique: true);
        }
    }
}
