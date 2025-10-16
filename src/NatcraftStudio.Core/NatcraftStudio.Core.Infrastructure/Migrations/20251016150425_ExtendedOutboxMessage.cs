using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NatcraftStudio.Core.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ExtendedOutboxMessage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MessageType",
                schema: "Infrastructure",
                table: "OutboxMessages",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MessageType",
                schema: "Infrastructure",
                table: "OutboxMessages");
        }
    }
}
