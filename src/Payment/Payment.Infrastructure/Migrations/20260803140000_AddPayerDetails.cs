using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Payment.Infrastructure.Persistence;

#nullable disable

namespace Payment.Infrastructure.Migrations;

[DbContext(typeof(PaymentDbContext))]
[Migration("20260803140000_AddPayerDetails")]
public partial class AddPayerDetails : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "PayerAccount",
            table: "Payments",
            type: "character varying(80)",
            maxLength: 80,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "PayerName",
            table: "Payments",
            type: "character varying(120)",
            maxLength: 120,
            nullable: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "PayerAccount", table: "Payments");
        migrationBuilder.DropColumn(name: "PayerName", table: "Payments");
    }
}
