using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SPEEDYPHONEFIX.v2.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCatalogRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_product_tbl_category_tbl_cat_id",
                table: "product_tbl");

            migrationBuilder.AddForeignKey(
                name: "FK_product_tbl_category_tbl_cat_id",
                table: "product_tbl",
                column: "cat_id",
                principalTable: "category_tbl",
                principalColumn: "cat_id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_product_tbl_category_tbl_cat_id",
                table: "product_tbl");

            migrationBuilder.AddForeignKey(
                name: "FK_product_tbl_category_tbl_cat_id",
                table: "product_tbl",
                column: "cat_id",
                principalTable: "category_tbl",
                principalColumn: "cat_id");
        }
    }
}
