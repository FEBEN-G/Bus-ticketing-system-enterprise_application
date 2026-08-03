using System;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Payment.Infrastructure.Persistence;

#nullable disable

namespace Payment.Infrastructure.Migrations;

[DbContext(typeof(PaymentDbContext))]
[Migration("20260803120000_AddPaymentReceipt")]
public partial class AddPaymentReceipt : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "ReceiptContentType",
            table: "Payments",
            type: "character varying(100)",
            maxLength: 100,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "ReceiptPath",
            table: "Payments",
            type: "character varying(500)",
            maxLength: 500,
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "ReceiptUploadedAtUtc",
            table: "Payments",
            type: "timestamp with time zone",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Payments_BookingId",
            table: "Payments",
            column: "BookingId");

        migrationBuilder.CreateIndex(
            name: "IX_Payments_Status",
            table: "Payments",
            column: "Status");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(name: "IX_Payments_BookingId", table: "Payments");
        migrationBuilder.DropIndex(name: "IX_Payments_Status", table: "Payments");

        migrationBuilder.DropColumn(name: "ReceiptContentType", table: "Payments");
        migrationBuilder.DropColumn(name: "ReceiptPath", table: "Payments");
        migrationBuilder.DropColumn(name: "ReceiptUploadedAtUtc", table: "Payments");
    }
}
