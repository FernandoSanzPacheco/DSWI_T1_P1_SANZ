using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DSW_T1_P1_SANZ.Migrations
{
    /// <inheritdoc />
    public partial class MigracionDatosPrueba : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Cursos",
                columns: new[] { "CursoId", "CodigoCurso", "Creditos", "HorasSemanales", "NivelAcademicoId", "NombreCurso" },
                values: new object[] { 3, "PS01", 5, 5, 2, "Pruebas de Software" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Cursos",
                keyColumn: "CursoId",
                keyValue: 3);
        }
    }
}
