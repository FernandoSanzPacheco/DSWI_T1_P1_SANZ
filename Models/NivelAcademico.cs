using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace DSW_T1_P1_SANZ.Models
{
    public class NivelAcademico
    {
        [Key]
        public int NivelAcademicoId { get; set; }

        public string Descripcion { get; set; } = string.Empty;

        public int Orden { get; set; }

        // Relación
        [JsonIgnore]
        public ICollection<Curso> Cursos { get; set; }
    }
}
