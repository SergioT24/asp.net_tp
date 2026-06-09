using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Web.Data.Migrations.DbContext
{
    /// <inheritdoc />
    public partial class AutoMigration_DemoUNLZ_20260526191640 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Productos",
                columns: table => new
                {
                    IdProducto = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Precio = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Productos", x => x.IdProducto);
                });

            migrationBuilder.CreateTable(
                name: "ProductoVariantes",
                columns: table => new
                {
                    IdVariante = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdProducto = table.Column<int>(type: "int", nullable: false),
                    Color = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Talle = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Stock = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductoVariantes", x => x.IdVariante);
                    table.ForeignKey(
                        name: "FK_ProductoVariantes_Productos_IdProducto",
                        column: x => x.IdProducto,
                        principalTable: "Productos",
                        principalColumn: "IdProducto",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Productos",
                columns: new[] { "IdProducto", "Activo", "Descripcion", "Nombre", "Precio" },
                values: new object[] { 1, true, "Calzas peluche estilo Morley.", "Calzas térmicas", 15000m });

            migrationBuilder.InsertData(
                table: "ProductoVariantes",
                columns: new[] { "IdVariante", "Color", "IdProducto", "Stock", "Talle" },
                values: new object[,]
                {
                    { 1, "Negro", 1, 15, "S" },
                    { 2, "Gris Claro", 1, 10, "S" },
                    { 3, "Gris Oscuro", 1, 8, "S" },
                    { 4, "Negro", 1, 10, "M" },
                    { 5, "Gris Claro", 1, 8, "M" },
                    { 6, "Gris Oscuro", 1, 10, "M" },
                    { 7, "Negro", 1, 8, "L" },
                    { 8, "Gris Claro", 1, 8, "L" },
                    { 9, "Gris Oscuro", 1, 8, "L" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProductoVariantes_IdProducto",
                table: "ProductoVariantes",
                column: "IdProducto");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProductoVariantes");

            migrationBuilder.DropTable(
                name: "Productos");
        }
    }
}
