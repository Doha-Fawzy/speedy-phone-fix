using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SPEEDYPHONEFIX.v2.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "category_tbl",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_category_tbl", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "sub_category_tbl",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    category_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sub_category_tbl", x => x.id);
                    table.ForeignKey(
                        name: "FK_sub_category_tbl_category_tbl_category_id",
                        column: x => x.category_id,
                        principalTable: "category_tbl",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "product_tbl",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    slug = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    is_active = table.Column<bool>(type: "bit", nullable: false),
                    order_num = table.Column<int>(type: "int", nullable: false),
                    sub_category_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_product_tbl", x => x.id);
                    table.ForeignKey(
                        name: "FK_product_tbl_sub_category_tbl_sub_category_id",
                        column: x => x.sub_category_id,
                        principalTable: "sub_category_tbl",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "repair_price_tbl",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    product_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_repair_price_tbl", x => x.id);
                    table.ForeignKey(
                        name: "FK_repair_price_tbl_product_tbl_product_id",
                        column: x => x.product_id,
                        principalTable: "product_tbl",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_product_tbl_sub_category_id",
                table: "product_tbl",
                column: "sub_category_id");

            migrationBuilder.CreateIndex(
                name: "IX_repair_price_tbl_product_id",
                table: "repair_price_tbl",
                column: "product_id");

            migrationBuilder.CreateIndex(
                name: "IX_sub_category_tbl_category_id",
                table: "sub_category_tbl",
                column: "category_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "repair_price_tbl");

            migrationBuilder.DropTable(
                name: "product_tbl");

            migrationBuilder.DropTable(
                name: "sub_category_tbl");

            migrationBuilder.DropTable(
                name: "category_tbl");
        }
    }
}
