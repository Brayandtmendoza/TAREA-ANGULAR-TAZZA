using Microsoft.AspNetCore.Mvc;
using Mvc.Api.DbModel;
using Mvc.Bussnies;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mvc.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PezController : ControllerBase
    {
        private readonly IPezBussnies _pezBussnies;

        public PezController(IPezBussnies pezBussnies)
        {
            _pezBussnies = pezBussnies;
        }

        // GET: api/Pez
        [HttpGet]
        public async Task<ActionResult<List<Pez>>> Get()
        {
            return await _pezBussnies.GetAllPeces();
        }

        // GET: api/Pez/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Pez>> Get(int id)
        {
            var pez = await _pezBussnies.GetPezById(id);
            if (pez == null) return NotFound();
            return pez;
        }

        // POST: api/Pez
        [HttpPost]
        public async Task<ActionResult<int>> Post([FromBody] Pez pez)
        {
            return await _pezBussnies.InsertPez(pez);
        }

        // PUT: api/Pez
        [HttpPut]
        public async Task<ActionResult<bool>> Put([FromBody] Pez pez)
        {
            return await _pezBussnies.UpdatePez(pez);
        }

        // DELETE: api/Pez/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            return await _pezBussnies.DeletePez(id);
        }
    }
}