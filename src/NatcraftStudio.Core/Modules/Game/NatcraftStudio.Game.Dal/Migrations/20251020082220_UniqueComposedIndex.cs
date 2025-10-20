using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NatcraftStudio.Game.Dal.Migrations
{
    /// <inheritdoc />
    public partial class UniqueComposedIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Members_CampaignId",
                schema: "GameDomain",
                table: "Members");

            migrationBuilder.DropIndex(
                name: "IX_Members_EmailAddress",
                schema: "GameDomain",
                table: "Members");

            migrationBuilder.AddColumn<int>(
                name: "MemberRoleCode",
                schema: "GameDomain",
                table: "Invites",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                schema: "GameDomain",
                table: "Campaigns",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128);

            migrationBuilder.AlterColumn<string>(
                name: "Synopsis",
                schema: "GameDomain",
                table: "Campaigns",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Members_CampaignId_EmailAddress",
                schema: "GameDomain",
                table: "Members",
                columns: new[] { "CampaignId", "EmailAddress" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Members_CampaignId_EmailAddress",
                schema: "GameDomain",
                table: "Members");

            migrationBuilder.DropColumn(
                name: "MemberRoleCode",
                schema: "GameDomain",
                table: "Invites");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                schema: "GameDomain",
                table: "Campaigns",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "Synopsis",
                schema: "GameDomain",
                table: "Campaigns",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Members_CampaignId",
                schema: "GameDomain",
                table: "Members",
                column: "CampaignId");

            migrationBuilder.CreateIndex(
                name: "IX_Members_EmailAddress",
                schema: "GameDomain",
                table: "Members",
                column: "EmailAddress",
                unique: true);
        }
    }
}
