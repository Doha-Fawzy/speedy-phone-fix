using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SPEEDYPHONEFIX.v2.Migrations
{
    /// <inheritdoc />
    public partial class AddSeoManagementModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "seo_records_tbl",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    section_name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    title_sv = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    desc_sv = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    keywords_sv = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    title_en = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    desc_en = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    keywords_en = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_seo_records_tbl", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SeoRecord_SectionName",
                table: "seo_records_tbl",
                column: "section_name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "seo_records_tbl");
        }
    }
}
