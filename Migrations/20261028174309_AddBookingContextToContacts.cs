using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SPEEDYPHONEFIX.v2.Migrations
{
    /// <inheritdoc />
    public partial class AddBookingContextToContacts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "con_category_name",
                table: "contacts_tbl",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "con_estimated_price",
                table: "contacts_tbl",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_product_name",
                table: "contacts_tbl",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_repair_service_title",
                table: "contacts_tbl",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_subcategory_name",
                table: "contacts_tbl",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "con_category_name",
                table: "contacts_tbl");

            migrationBuilder.DropColumn(
                name: "con_estimated_price",
                table: "contacts_tbl");

            migrationBuilder.DropColumn(
                name: "con_product_name",
                table: "contacts_tbl");

            migrationBuilder.DropColumn(
                name: "con_repair_service_title",
                table: "contacts_tbl");

            migrationBuilder.DropColumn(
                name: "con_subcategory_name",
                table: "contacts_tbl");
        }
    }
}
