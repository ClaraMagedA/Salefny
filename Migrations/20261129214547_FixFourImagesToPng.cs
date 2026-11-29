using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SalefnyMVC.Migrations
{
    /// <inheritdoc />
    public partial class FixFourImagesToPng : Migration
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
                keyValue: 110,
                column: "ImagePath",
                value: "/images/drone-dji-air3.png");

            migrationBuilder.UpdateData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 112,
                column: "ImagePath",
                value: "/images/digital-thermometer.png");

            migrationBuilder.UpdateData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 118,
                column: "ImagePath",
                value: "/images/steam-cleaner.png");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 103,
                column: "ImagePath",
                value: "/images/projector-4K.jpg");

            migrationBuilder.UpdateData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 110,
                column: "ImagePath",
                value: "/images/drone-dji-air3.jpg");

            migrationBuilder.UpdateData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 112,
                column: "ImagePath",
                value: "/images/digital-thermometer.jpg");

            migrationBuilder.UpdateData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 118,
                column: "ImagePath",
                value: "/images/steam-cleaner.jpg");
        }
    }
}
