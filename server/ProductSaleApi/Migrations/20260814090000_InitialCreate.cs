using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ProductSaleApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Size = table.Column<int>(type: "int", nullable: false),
                    Picture = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: true),
                    OnSale = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                });

            migrationBuilder.CreateTable(
                name: "Sales",
                columns: table => new
                {
                    SaleId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Date = table.Column<DateTime>(type: "date", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sales", x => x.SaleId);
                    table.ForeignKey(
                        name: "FK_Sales_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "OnSale", "Picture", "Price", "ProductName", "Size" },
                values: new object[,]
                {
                    { 1, true, "macbook-air-m1.jpg", 114900.00m, "MacBook Air 13\" M1", 1 },
                    { 2, false, "gemibook-pro-14.png", 46500.00m, "GemiBook Pro 14", 2 },
                    { 3, true, "hp-pavilion-15.jpg", 98500.00m, "HP Pavilion Gaming 15", 3 },
                    { 4, false, "dell-inspiron-14.jpg", 87900.00m, "Dell Inspiron 14 2-in-1", 2 },
                    { 5, false, "vortex-tower-pc.jpg", 62000.00m, "Vortex Tower Desktop PC", 3 },
                    { 6, true, "fusion-aio-24.png", 74500.00m, "Fusion All-in-One 24\"", 3 }
                });

            migrationBuilder.InsertData(
                table: "Sales",
                columns: new[] { "SaleId", "Date", "ProductId", "Quantity" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 18 },
                    { 2, new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 25 },
                    { 3, new DateTime(2026, 6, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 31 },
                    { 4, new DateTime(2026, 2, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 12 },
                    { 5, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 9 },
                    { 6, new DateTime(2026, 1, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 22 },
                    { 7, new DateTime(2026, 4, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 27 },
                    { 8, new DateTime(2026, 7, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 34 },
                    { 9, new DateTime(2026, 3, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 15 },
                    { 10, new DateTime(2026, 6, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 20 },
                    { 11, new DateTime(2026, 2, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 7 },
                    { 12, new DateTime(2026, 7, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 11 },
                    { 13, new DateTime(2026, 4, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 16 },
                    { 14, new DateTime(2026, 7, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 24 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_ProductName",
                table: "Products",
                column: "ProductName");

            migrationBuilder.CreateIndex(
                name: "IX_Sales_Date",
                table: "Sales",
                column: "Date");

            migrationBuilder.CreateIndex(
                name: "IX_Sales_ProductId",
                table: "Sales",
                column: "ProductId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Sales");

            migrationBuilder.DropTable(
                name: "Products");
        }
    }
}
