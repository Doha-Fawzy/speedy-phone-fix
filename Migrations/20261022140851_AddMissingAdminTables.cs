using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SPEEDYPHONEFIX.v2.Migrations
{
    /// <inheritdoc />
    public partial class AddMissingAdminTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "service_tbl",
                columns: table => new
                {
                    ser_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ser_title = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ser_image = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ser_desc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ser_seo_keywords = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ser_seo_desc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ser_is_active = table.Column<bool>(type: "bit", nullable: false),
                    ser_order = table.Column<int>(type: "int", nullable: false),
                    ser_date = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_service_tbl", x => x.ser_id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "service_tbl");
        }
    }
}
