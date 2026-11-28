using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SPEEDYPHONEFIX.v2.Migrations
{
    /// <inheritdoc />
    public partial class AddBilingualBlogEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "blog_category_tbl",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name_sv = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    slug_sv = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    name_en = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    slug_en = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_blog_category_tbl", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "blog_post_tbl",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    featured_image_url = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    is_published = table.Column<bool>(type: "bit", nullable: false),
                    creation_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    category_id = table.Column<int>(type: "int", nullable: false),
                    title_sv = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    slug_sv = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    content_sv = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    excerpt_sv = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    meta_title_sv = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: true),
                    meta_description_sv = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    title_en = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    slug_en = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    content_en = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    excerpt_en = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    meta_title_en = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: true),
                    meta_description_en = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_blog_post_tbl", x => x.id);
                    table.ForeignKey(
                        name: "FK_blog_post_tbl_blog_category_tbl_category_id",
                        column: x => x.category_id,
                        principalTable: "blog_category_tbl",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BlogCategory_SlugEn",
                table: "blog_category_tbl",
                column: "slug_en");

            migrationBuilder.CreateIndex(
                name: "IX_BlogCategory_SlugSv",
                table: "blog_category_tbl",
                column: "slug_sv");

            migrationBuilder.CreateIndex(
                name: "IX_blog_post_tbl_category_id",
                table: "blog_post_tbl",
                column: "category_id");

            migrationBuilder.CreateIndex(
                name: "IX_BlogPost_IsPublished_CreationDate",
                table: "blog_post_tbl",
                columns: new[] { "is_published", "creation_date" });

            migrationBuilder.CreateIndex(
                name: "IX_BlogPost_SlugEn",
                table: "blog_post_tbl",
                column: "slug_en");

            migrationBuilder.CreateIndex(
                name: "IX_BlogPost_SlugSv",
                table: "blog_post_tbl",
                column: "slug_sv");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "blog_post_tbl");

            migrationBuilder.DropTable(
                name: "blog_category_tbl");
        }
    }
}
