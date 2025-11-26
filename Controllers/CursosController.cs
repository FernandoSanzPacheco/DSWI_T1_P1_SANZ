using DSW_T1_P1_SANZ.Data;
using DSW_T1_P1_SANZ.Models;
using Microsoft.AspNetCore.Mvc;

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

        [HttpGet("ListarCursosPorNivel/{nivelId}")]
        public ActionResult<List<Curso>> ListarCursosPorNivel(int nivelId)
        {
            // Consulta para filtrar
            var cursos = _context.Cursos
                                 .Where(c => c.NivelAcademicoId == nivelId)
                                 .ToList();

            if (cursos.Count == 0)
            {
                return NotFound("No se encontraron cursos para este nivel académico.");
            }

            return Ok(cursos);
        }
    }
}
