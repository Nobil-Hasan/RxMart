using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RxMartBd.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddFaqVisibility : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsVisible",
                table: "ProductFaqs",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsVisible",
                table: "ProductFaqs");
        }
    }
}
