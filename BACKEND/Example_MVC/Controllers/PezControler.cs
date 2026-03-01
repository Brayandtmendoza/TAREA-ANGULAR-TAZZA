using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DbModel.demoDb; // Namespace de tu _demoContext 
using Mvc.Api.DbModel; // Namespace de tus modelos Pez y CategoriaPez [cite: 1, 2]

namespace Example_MVC.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PezController : ControllerBase
    {
        private readonly _demoContext _context;

        public PezController(_demoContext context)
        {
            _context = context;
        }

        // GET: api/Pez
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Pez>>> GetPeces()
        {
            // Retorna la lista de peces directamente desde la base de datos
            return await _context.Pez.ToListAsync();
        }

        // GET: api/Pez/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Pez>> GetPez(int id)
        {
            var pez = await _context.Pez.FindAsync(id);

            if (pez == null)
            {
                return NotFound();
            }

            return pez;
        }
    }
}
