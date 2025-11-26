using DSW_T1_P1_SANZ.Models;
using Microsoft.EntityFrameworkCore;

namespace DSW_T1_P1_SANZ.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Curso> Cursos { get; set; }
        public DbSet<NivelAcademico> NivelesAcademicos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relación 1 a muchos
            modelBuilder.Entity<NivelAcademico>()
                .HasMany(n => n.Cursos)
                .WithOne(c => c.NivelAcademico)
                .HasForeignKey(c => c.NivelAcademicoId);

            // Datos de prueba
            modelBuilder.Entity<NivelAcademico>().HasData(
                new NivelAcademico { NivelAcademicoId = 1, Descripcion = "Pregrado", Orden = 1 },
                new NivelAcademico { NivelAcademicoId = 2, Descripcion = "Maestría", Orden = 2 }
            );

            modelBuilder.Entity<Curso>().HasData(
               new Curso { CursoId = 1, CodigoCurso = "M01", NombreCurso = "Matemática I", Creditos = 4, HorasSemanales = 6, NivelAcademicoId = 1 },
               new Curso { CursoId = 2, CodigoCurso = "IA01", NombreCurso = "Inteligencia Artificial", Creditos = 5, HorasSemanales = 4, NivelAcademicoId = 2 },
               new Curso { CursoId = 3, CodigoCurso = "PS01", NombreCurso = "Pruebas de Software", Creditos = 5, HorasSemanales = 5, NivelAcademicoId = 2 }
           );
        }
    }
}
