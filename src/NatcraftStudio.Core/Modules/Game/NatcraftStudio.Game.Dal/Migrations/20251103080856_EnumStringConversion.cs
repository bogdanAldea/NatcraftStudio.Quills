using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NatcraftStudio.Game.Dal.Migrations
{
    /// <inheritdoc />
    public partial class EnumStringConversion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Role",
                schema: "GameDomain",
                table: "Members",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "StatusCode",
                schema: "GameDomain",
                table: "Invites",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "EdgeCode",
                schema: "GameDomain",
                table: "Edges",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Publication",
                schema: "GameDomain",
                table: "Campaigns",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Mode",
                schema: "GameDomain",
                table: "Campaigns",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Activity",
                schema: "GameDomain",
                table: "Campaigns",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_Invites_CampaignId",
                schema: "GameDomain",
                table: "Invites",
                column: "CampaignId");

            migrationBuilder.AddForeignKey(
                name: "FK_Invites_Campaigns_CampaignId",
                schema: "GameDomain",
                table: "Invites",
                column: "CampaignId",
                principalSchema: "GameDomain",
                principalTable: "Campaigns",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Invites_Campaigns_CampaignId",
                schema: "GameDomain",
                table: "Invites");

            migrationBuilder.DropIndex(
                name: "IX_Invites_CampaignId",
                schema: "GameDomain",
                table: "Invites");

            migrationBuilder.AlterColumn<int>(
                name: "Role",
                schema: "GameDomain",
                table: "Members",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "StatusCode",
                schema: "GameDomain",
                table: "Invites",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "EdgeCode",
                schema: "GameDomain",
                table: "Edges",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "Publication",
                schema: "GameDomain",
                table: "Campaigns",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "Mode",
                schema: "GameDomain",
                table: "Campaigns",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "Activity",
                schema: "GameDomain",
                table: "Campaigns",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }
    }
}
