using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KirtasiyeMagazasi.Migrations
{
    /// <inheritdoc />
    public partial class FixProductId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProductId",
                table: "categories");

            migrationBuilder.RenameColumn(
                name: "Stok",
                table: "products",
                newName: "Stock");

            migrationBuilder.AlterColumn<decimal>(
                name: "Price",
                table: "products",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Stock",
                table: "products",
                newName: "Stok");

            migrationBuilder.AlterColumn<string>(
                name: "Price",
                table: "products",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<int>(
                name: "ProductId",
                table: "categories",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
