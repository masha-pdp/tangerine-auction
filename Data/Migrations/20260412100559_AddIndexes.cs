using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TangerineAuction.Data.Migrations
{
    public partial class AddIndexes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_TangerineLots_AuctionEndTime",
                table: "TangerineLots",
                column: "AuctionEndTime");

            migrationBuilder.CreateIndex(
                name: "IX_TangerineLots_Status",
                table: "TangerineLots",
                column: "Status");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TangerineLots_AuctionEndTime",
                table: "TangerineLots");

            migrationBuilder.DropIndex(
                name: "IX_TangerineLots_Status",
                table: "TangerineLots");
        }
    }
}
