using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DSW_T1_P1_SANZ.Models
{
    public class Curso
    {
        [Key]
        public int CursoId { get; set; }

        public string CodigoCurso { get; set; } = string.Empty;

        public string NombreCurso { get; set; } = string.Empty;

        public int Creditos { get; set; }

        public int HorasSemanales { get; set; }

        // Clave foránea
        public int NivelAcademicoId { get; set; }

        // Propiedad de navegación
        [ForeignKey("NivelAcademicoId")]
        public NivelAcademico? NivelAcademico { get; set; }
    }
}
