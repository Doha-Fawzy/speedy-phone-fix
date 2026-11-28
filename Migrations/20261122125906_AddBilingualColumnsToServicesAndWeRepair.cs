using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SPEEDYPHONEFIX.v2.Migrations
{
    /// <inheritdoc />
    public partial class AddBilingualColumnsToServicesAndWeRepair : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "rep_desc_en",
                table: "we_repair_tbl",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "rep_title_en",
                table: "we_repair_tbl",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ser_desc_en",
                table: "service_tbl",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ser_title_en",
                table: "service_tbl",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "rep_desc_en",
                table: "we_repair_tbl");

            migrationBuilder.DropColumn(
                name: "rep_title_en",
                table: "we_repair_tbl");

            migrationBuilder.DropColumn(
                name: "ser_desc_en",
                table: "service_tbl");

            migrationBuilder.DropColumn(
                name: "ser_title_en",
                table: "service_tbl");
        }
    }
}
