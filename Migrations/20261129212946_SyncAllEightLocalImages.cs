using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SalefnyMVC.Migrations
{
    /// <inheritdoc />
    public partial class SyncAllEightLocalImages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 103,
                column: "ImagePath",
                value: "/images/projector-4K.png");

            migrationBuilder.UpdateData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 107,
                column: "ImagePath",
                value: "/images/esspresso-machine.png");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 103,
                column: "ImagePath",
                value: "/images/projector-4k.png");

            migrationBuilder.UpdateData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 107,
                column: "ImagePath",
                value: "https://images.unsplash.com/photo-1572569511254-d8f925fe2cbb?auto=format&fit=crop&w=600&q=80");
        }
    }
}
