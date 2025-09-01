using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NatcraftStudio.Identity.Dal.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "NatcraftStudio.Identity");

            migrationBuilder.CreateTable(
                name: "Accounts",
                schema: "NatcraftStudio.Identity",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdentityId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Fullname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Initials = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Accounts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                schema: "NatcraftStudio.Identity",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SystemApps",
                schema: "NatcraftStudio.Identity",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemApps", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Player",
                schema: "NatcraftStudio.Identity",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CampaignId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AccountId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Player", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Player_Accounts_AccountId",
                        column: x => x.AccountId,
                        principalSchema: "NatcraftStudio.Identity",
                        principalTable: "Accounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Player_Roles_RoleId",
                        column: x => x.RoleId,
                        principalSchema: "NatcraftStudio.Identity",
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Player_AccountId",
                schema: "NatcraftStudio.Identity",
                table: "Player",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Player_RoleId",
                schema: "NatcraftStudio.Identity",
                table: "Player",
                column: "RoleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Player",
                schema: "NatcraftStudio.Identity");

            migrationBuilder.DropTable(
                name: "SystemApps",
                schema: "NatcraftStudio.Identity");

            migrationBuilder.DropTable(
                name: "Accounts",
                schema: "NatcraftStudio.Identity");

            migrationBuilder.DropTable(
                name: "Roles",
                schema: "NatcraftStudio.Identity");
        }
    }
}
