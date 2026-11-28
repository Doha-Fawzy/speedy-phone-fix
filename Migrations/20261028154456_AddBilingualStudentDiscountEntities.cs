using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SPEEDYPHONEFIX.v2.Migrations
{
    /// <inheritdoc />
    public partial class AddBilingualStudentDiscountEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "rabatt",
                table: "student_rabatt_tbl",
                newName: "content_sv");

            migrationBuilder.AddColumn<string>(
                name: "content_en",
                table: "student_rabatt_tbl",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "content_en",
                table: "student_rabatt_tbl");

            migrationBuilder.RenameColumn(
                name: "content_sv",
                table: "student_rabatt_tbl",
                newName: "rabatt");
        }
    }
}
