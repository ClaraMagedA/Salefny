using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SalefnyMVC.Migrations
{
    /// <inheritdoc />
    public partial class AddDocumentBackAndPaymentVerification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BackIdImagePath",
                table: "IdentityVerifications",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentReceiptPath",
                table: "Bookings",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentRejectionReason",
                table: "Bookings",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentSender",
                table: "Bookings",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentTransactionId",
                table: "Bookings",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PaymentVerificationStatus",
                table: "Bookings",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "PaymentVerifiedAt",
                table: "Bookings",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentVerifiedByUserId",
                table: "Bookings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_PaymentTransactionId",
                table: "Bookings",
                column: "PaymentTransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_PaymentVerificationStatus",
                table: "Bookings",
                column: "PaymentVerificationStatus");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Bookings_PaymentTransactionId",
                table: "Bookings");

            migrationBuilder.DropIndex(
                name: "IX_Bookings_PaymentVerificationStatus",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "BackIdImagePath",
                table: "IdentityVerifications");

            migrationBuilder.DropColumn(
                name: "PaymentReceiptPath",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "PaymentRejectionReason",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "PaymentSender",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "PaymentTransactionId",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "PaymentVerificationStatus",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "PaymentVerifiedAt",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "PaymentVerifiedByUserId",
                table: "Bookings");
        }
    }
}
