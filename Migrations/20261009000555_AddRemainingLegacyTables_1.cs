using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SPEEDYPHONEFIX.v2.Migrations
{
    /// <inheritdoc />
    public partial class AddRemainingLegacyTables_1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_product_tbl_sub_category_tbl_sub_category_id",
                table: "product_tbl");

            migrationBuilder.DropForeignKey(
                name: "FK_repair_price_tbl_product_tbl_product_id",
                table: "repair_price_tbl");

            migrationBuilder.DropForeignKey(
                name: "FK_sub_category_tbl_category_tbl_category_id",
                table: "sub_category_tbl");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "sub_category_tbl",
                newName: "sub_name");

            migrationBuilder.RenameColumn(
                name: "category_id",
                table: "sub_category_tbl",
                newName: "cat_id");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "sub_category_tbl",
                newName: "sub_cat");

            migrationBuilder.RenameIndex(
                name: "IX_sub_category_tbl_category_id",
                table: "sub_category_tbl",
                newName: "IX_sub_category_tbl_cat_id");

            migrationBuilder.RenameColumn(
                name: "product_id",
                table: "repair_price_tbl",
                newName: "pro_id");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "repair_price_tbl",
                newName: "rep_id");

            migrationBuilder.RenameIndex(
                name: "IX_repair_price_tbl_product_id",
                table: "repair_price_tbl",
                newName: "IX_repair_price_tbl_pro_id");

            migrationBuilder.RenameColumn(
                name: "sub_category_id",
                table: "product_tbl",
                newName: "sub_cat");

            migrationBuilder.RenameColumn(
                name: "slug",
                table: "product_tbl",
                newName: "pro_link");

            migrationBuilder.RenameColumn(
                name: "order_num",
                table: "product_tbl",
                newName: "pro_order");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "product_tbl",
                newName: "pro_name");

            migrationBuilder.RenameColumn(
                name: "is_active",
                table: "product_tbl",
                newName: "pro_is_active");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "product_tbl",
                newName: "pro_id");

            migrationBuilder.RenameIndex(
                name: "IX_product_tbl_sub_category_id",
                table: "product_tbl",
                newName: "IX_product_tbl_sub_cat");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "category_tbl",
                newName: "cat_name");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "category_tbl",
                newName: "cat_id");

            migrationBuilder.AlterColumn<string>(
                name: "sub_name",
                table: "sub_category_tbl",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<int>(
                name: "cat_id",
                table: "sub_category_tbl",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<DateTime>(
                name: "sub_date_add",
                table: "sub_category_tbl",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "sub_desc",
                table: "sub_category_tbl",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "sub_image",
                table: "sub_category_tbl",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "sub_is_active",
                table: "sub_category_tbl",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "sub_keywords",
                table: "sub_category_tbl",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "sub_link",
                table: "sub_category_tbl",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "sub_order",
                table: "sub_category_tbl",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "sub_seo_desc",
                table: "sub_category_tbl",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "pro_id",
                table: "repair_price_tbl",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            // Drop the primary key constraint before altering the column type
            migrationBuilder.Sql("ALTER TABLE [repair_price_tbl] DROP CONSTRAINT [PK_repair_price_tbl];");

            migrationBuilder.AlterColumn<long>(
                name: "rep_id",
                table: "repair_price_tbl",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            // Recreate the primary key constraint
            migrationBuilder.Sql("ALTER TABLE [repair_price_tbl] ADD CONSTRAINT [PK_repair_price_tbl] PRIMARY KEY CLUSTERED ([rep_id]);");

            migrationBuilder.AddColumn<string>(
                name: "breif",
                table: "repair_price_tbl",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "creation_date",
                table: "repair_price_tbl",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<decimal>(
                name: "discount",
                table: "repair_price_tbl",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
                name: "is_active",
                table: "repair_price_tbl",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "out_of_stock",
                table: "repair_price_tbl",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "rep_image",
                table: "repair_price_tbl",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "rep_order",
                table: "repair_price_tbl",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "seo_description",
                table: "repair_price_tbl",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "seo_keywords",
                table: "repair_price_tbl",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "title",
                table: "repair_price_tbl",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "sub_cat",
                table: "product_tbl",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "pro_link",
                table: "product_tbl",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "pro_name",
                table: "product_tbl",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            // Drop the primary key constraint before altering the column type
            migrationBuilder.Sql("ALTER TABLE [product_tbl] DROP CONSTRAINT [PK_product_tbl];");

            migrationBuilder.AlterColumn<long>(
                name: "pro_id",
                table: "product_tbl",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            // Recreate the primary key constraint
            migrationBuilder.Sql("ALTER TABLE [product_tbl] ADD CONSTRAINT [PK_product_tbl] PRIMARY KEY CLUSTERED ([pro_id]);");

            migrationBuilder.AddColumn<int>(
                name: "cat_id",
                table: "product_tbl",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "pro_add_date",
                table: "product_tbl",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "pro_desc",
                table: "product_tbl",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "pro_discount",
                table: "product_tbl",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "pro_image",
                table: "product_tbl",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "pro_keywords",
                table: "product_tbl",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "pro_price",
                table: "product_tbl",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "pro_seo_desc",
                table: "product_tbl",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "cat_name",
                table: "category_tbl",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            migrationBuilder.AddColumn<DateTime>(
                name: "cat_date_add",
                table: "category_tbl",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "cat_desc",
                table: "category_tbl",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "cat_discount",
                table: "category_tbl",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "cat_image",
                table: "category_tbl",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "cat_is_active",
                table: "category_tbl",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "cat_keywords",
                table: "category_tbl",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "cat_link",
                table: "category_tbl",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "cat_order",
                table: "category_tbl",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "cat_price",
                table: "category_tbl",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "cat_seo_desc",
                table: "category_tbl",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "contacts_tbl",
                columns: table => new
                {
                    con_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    con_name = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    con_email = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    con_phone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    con_subject = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    con_message = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    con_creation_date = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_contacts_tbl", x => x.con_id);
                });

            migrationBuilder.CreateTable(
                name: "we_repair_tbl",
                columns: table => new
                {
                    rep_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    rep_title = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    rep_image = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    rep_desc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    rep_seo_keywords = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    rep_seo_desc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    rep_is_active = table.Column<bool>(type: "bit", nullable: false),
                    rep_order = table.Column<int>(type: "int", nullable: false),
                    rep_date = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_we_repair_tbl", x => x.rep_id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_product_tbl_cat_id",
                table: "product_tbl",
                column: "cat_id");

            migrationBuilder.AddForeignKey(
                name: "FK_product_tbl_category_tbl_cat_id",
                table: "product_tbl",
                column: "cat_id",
                principalTable: "category_tbl",
                principalColumn: "cat_id");

            migrationBuilder.AddForeignKey(
                name: "FK_product_tbl_sub_category_tbl_sub_cat",
                table: "product_tbl",
                column: "sub_cat",
                principalTable: "sub_category_tbl",
                principalColumn: "sub_cat",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_repair_price_tbl_product_tbl_pro_id",
                table: "repair_price_tbl",
                column: "pro_id",
                principalTable: "product_tbl",
                principalColumn: "pro_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_sub_category_tbl_category_tbl_cat_id",
                table: "sub_category_tbl",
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

            migrationBuilder.DropForeignKey(
                name: "FK_product_tbl_sub_category_tbl_sub_cat",
                table: "product_tbl");

            migrationBuilder.DropForeignKey(
                name: "FK_repair_price_tbl_product_tbl_pro_id",
                table: "repair_price_tbl");

            migrationBuilder.DropForeignKey(
                name: "FK_sub_category_tbl_category_tbl_cat_id",
                table: "sub_category_tbl");

            migrationBuilder.DropTable(
                name: "contacts_tbl");

            migrationBuilder.DropTable(
                name: "we_repair_tbl");

            migrationBuilder.DropIndex(
                name: "IX_product_tbl_cat_id",
                table: "product_tbl");

            migrationBuilder.DropColumn(
                name: "sub_date_add",
                table: "sub_category_tbl");

            migrationBuilder.DropColumn(
                name: "sub_desc",
                table: "sub_category_tbl");

            migrationBuilder.DropColumn(
                name: "sub_image",
                table: "sub_category_tbl");

            migrationBuilder.DropColumn(
                name: "sub_is_active",
                table: "sub_category_tbl");

            migrationBuilder.DropColumn(
                name: "sub_keywords",
                table: "sub_category_tbl");

            migrationBuilder.DropColumn(
                name: "sub_link",
                table: "sub_category_tbl");

            migrationBuilder.DropColumn(
                name: "sub_order",
                table: "sub_category_tbl");

            migrationBuilder.DropColumn(
                name: "sub_seo_desc",
                table: "sub_category_tbl");

            migrationBuilder.DropColumn(
                name: "breif",
                table: "repair_price_tbl");

            migrationBuilder.DropColumn(
                name: "creation_date",
                table: "repair_price_tbl");

            migrationBuilder.DropColumn(
                name: "discount",
                table: "repair_price_tbl");

            migrationBuilder.DropColumn(
                name: "is_active",
                table: "repair_price_tbl");

            migrationBuilder.DropColumn(
                name: "out_of_stock",
                table: "repair_price_tbl");

            migrationBuilder.DropColumn(
                name: "rep_image",
                table: "repair_price_tbl");

            migrationBuilder.DropColumn(
                name: "rep_order",
                table: "repair_price_tbl");

            migrationBuilder.DropColumn(
                name: "seo_description",
                table: "repair_price_tbl");

            migrationBuilder.DropColumn(
                name: "seo_keywords",
                table: "repair_price_tbl");

            migrationBuilder.DropColumn(
                name: "title",
                table: "repair_price_tbl");

            migrationBuilder.DropColumn(
                name: "cat_id",
                table: "product_tbl");

            migrationBuilder.DropColumn(
                name: "pro_add_date",
                table: "product_tbl");

            migrationBuilder.DropColumn(
                name: "pro_desc",
                table: "product_tbl");

            migrationBuilder.DropColumn(
                name: "pro_discount",
                table: "product_tbl");

            migrationBuilder.DropColumn(
                name: "pro_image",
                table: "product_tbl");

            migrationBuilder.DropColumn(
                name: "pro_keywords",
                table: "product_tbl");

            migrationBuilder.DropColumn(
                name: "pro_price",
                table: "product_tbl");

            migrationBuilder.DropColumn(
                name: "pro_seo_desc",
                table: "product_tbl");

            migrationBuilder.DropColumn(
                name: "cat_date_add",
                table: "category_tbl");

            migrationBuilder.DropColumn(
                name: "cat_desc",
                table: "category_tbl");

            migrationBuilder.DropColumn(
                name: "cat_discount",
                table: "category_tbl");

            migrationBuilder.DropColumn(
                name: "cat_image",
                table: "category_tbl");

            migrationBuilder.DropColumn(
                name: "cat_is_active",
                table: "category_tbl");

            migrationBuilder.DropColumn(
                name: "cat_keywords",
                table: "category_tbl");

            migrationBuilder.DropColumn(
                name: "cat_link",
                table: "category_tbl");

            migrationBuilder.DropColumn(
                name: "cat_order",
                table: "category_tbl");

            migrationBuilder.DropColumn(
                name: "cat_price",
                table: "category_tbl");

            migrationBuilder.DropColumn(
                name: "cat_seo_desc",
                table: "category_tbl");

            migrationBuilder.RenameColumn(
                name: "sub_name",
                table: "sub_category_tbl",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "cat_id",
                table: "sub_category_tbl",
                newName: "category_id");

            migrationBuilder.RenameColumn(
                name: "sub_cat",
                table: "sub_category_tbl",
                newName: "id");

            migrationBuilder.RenameIndex(
                name: "IX_sub_category_tbl_cat_id",
                table: "sub_category_tbl",
                newName: "IX_sub_category_tbl_category_id");

            migrationBuilder.RenameColumn(
                name: "pro_id",
                table: "repair_price_tbl",
                newName: "product_id");

            migrationBuilder.RenameColumn(
                name: "rep_id",
                table: "repair_price_tbl",
                newName: "id");

            migrationBuilder.RenameIndex(
                name: "IX_repair_price_tbl_pro_id",
                table: "repair_price_tbl",
                newName: "IX_repair_price_tbl_product_id");

            migrationBuilder.RenameColumn(
                name: "sub_cat",
                table: "product_tbl",
                newName: "sub_category_id");

            migrationBuilder.RenameColumn(
                name: "pro_order",
                table: "product_tbl",
                newName: "order_num");

            migrationBuilder.RenameColumn(
                name: "pro_name",
                table: "product_tbl",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "pro_link",
                table: "product_tbl",
                newName: "slug");

            migrationBuilder.RenameColumn(
                name: "pro_is_active",
                table: "product_tbl",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "pro_id",
                table: "product_tbl",
                newName: "id");

            migrationBuilder.RenameIndex(
                name: "IX_product_tbl_sub_cat",
                table: "product_tbl",
                newName: "IX_product_tbl_sub_category_id");

            migrationBuilder.RenameColumn(
                name: "cat_name",
                table: "category_tbl",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "cat_id",
                table: "category_tbl",
                newName: "id");

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "sub_category_tbl",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "category_id",
                table: "sub_category_tbl",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "product_id",
                table: "repair_price_tbl",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "id",
                table: "repair_price_tbl",
                type: "int",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<int>(
                name: "sub_category_id",
                table: "product_tbl",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "product_tbl",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "slug",
                table: "product_tbl",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<int>(
                name: "id",
                table: "product_tbl",
                type: "int",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "category_tbl",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_product_tbl_sub_category_tbl_sub_category_id",
                table: "product_tbl",
                column: "sub_category_id",
                principalTable: "sub_category_tbl",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_repair_price_tbl_product_tbl_product_id",
                table: "repair_price_tbl",
                column: "product_id",
                principalTable: "product_tbl",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_sub_category_tbl_category_tbl_category_id",
                table: "sub_category_tbl",
                column: "category_id",
                principalTable: "category_tbl",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
