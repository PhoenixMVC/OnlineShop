using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Phoenix.Data.Migrations
{
    /// <inheritdoc />
    public partial class cswww : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MaxAmountForFreeShipping",
                table: "Shippings",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaxAmountForFreeShipping",
                table: "Shippings");
        }
    }
}
