using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SalefnyMVC.Migrations
{
    /// <inheritdoc />
    public partial class UpdateLocalItemImages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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
                keyValue: 104,
                column: "ImagePath",
                value: "/images/hiking-backpack.png");

            migrationBuilder.UpdateData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 110,
                column: "ImagePath",
                value: "/images/drone-dji-air3.png");

            migrationBuilder.UpdateData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 111,
                column: "ImagePath",
                value: "/images/mountain-bike.png");

            migrationBuilder.UpdateData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 112,
                column: "ImagePath",
                value: "/images/digital-thermometer.png");

            migrationBuilder.UpdateData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 117,
                column: "ImagePath",
                value: "/images/electric-grill.png");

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
                value: "https://images.unsplash.com/photo-1517694712202-14dd9538aa97?auto=format&fit=crop&w=600&q=80");

            migrationBuilder.UpdateData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 104,
                column: "ImagePath",
                value: "https://images.unsplash.com/photo-1533090161767-e6ffed986c88?auto=format&fit=crop&w=600&q=80");

            migrationBuilder.UpdateData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 110,
                column: "ImagePath",
                value: "https://images.unsplash.com/photo-1498049794561-7780e7231661?auto=format&fit=crop&w=600&q=80");

            migrationBuilder.UpdateData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 111,
                column: "ImagePath",
                value: "https://images.unsplash.com/photo-1558618666-fcd25c85cd64?auto=format&fit=crop&w=600&q=80");

            migrationBuilder.UpdateData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 112,
                column: "ImagePath",
                value: "https://images.unsplash.com/photo-1523275335684-37898b6baf30?auto=format&fit=crop&w=600&q=80");

            migrationBuilder.UpdateData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 117,
                column: "ImagePath",
                value: "https://images.unsplash.com/photo-1555939594-58d7cb561ad1?auto=format&fit=crop&w=600&q=80");

            migrationBuilder.UpdateData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 118,
                column: "ImagePath",
                value: "https://images.unsplash.com/photo-1581578731548-c64695cc6952?auto=format&fit=crop&w=600&q=80");
        }
    }
}
