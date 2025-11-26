using DSW_T1_P1_SANZ.Data;
using DSW_T1_P1_SANZ.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DSW_T1_P1_SANZ.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CursosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CursosController(ApplicationDbContext context)
        {
            _context = context;
        }
        
        // Listar todos los cursos con sus niveles
        [HttpGet]
        public ActionResult<List<Curso>> GetCursos()
        {
            var cursos = _context.Cursos
                                 .Include(c => c.NivelAcademico)
                                 .ToList();
            return Ok(cursos);
        }

        // Obtener cursos por nivel
        [HttpGet("por-nivel/{nivelId}")]
        public ActionResult<List<Curso>> GetCursosPorNivel(int nivelId)
        {
            var cursos = _context.Cursos
                                 .Where(c => c.NivelAcademicoId == nivelId)
                                 .Include(c => c.NivelAcademico)
                                 .ToList();

            if (cursos.Count == 0)
            {
                return NotFound($"No se encontraron cursos para el nivel {nivelId}");
            }

            return Ok(cursos);
        }

        // Post para crear nuevo curso
        [HttpPost]
        public ActionResult<Curso> PostCurso([FromBody] Curso curso)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _context.Cursos.Add(curso);
            _context.SaveChanges();

            return StatusCode(201, curso);
        }

        // Put para actualizar curso
        [HttpPut("{id}")]
        public ActionResult PutCurso(int id, [FromBody] Curso curso)
        {
            if (id != curso.CursoId)
            {
                return BadRequest("El ID del curso no coincide.");
            }

            _context.Entry(curso).State = EntityState.Modified;

            try
            {
                _context.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Verificamos si el curso existe en caso de error
                if (!_context.Cursos.Any(c => c.CursoId == id))
                {
                    return NotFound($"El curso con ID {id} no existe.");
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }
    }
}