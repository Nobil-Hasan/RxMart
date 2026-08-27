using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RxMartBd.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddInitialQuantityToFlashDealItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "InitialQuantity",
                table: "FlashDealItems",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InitialQuantity",
                table: "FlashDealItems");
        }
    }
}
