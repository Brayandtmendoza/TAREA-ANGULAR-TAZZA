using Microsoft.AspNetCore.Mvc;
using Mvc.Api.DbModel;
using Mvc.Bussnies;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mvc.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriaPezController : ControllerBase
    {
        private readonly ICategoriaPezBussnies _categoriaPezBussnies;

        public CategoriaPezController(ICategoriaPezBussnies categoriaPezBussnies)
        {
            _categoriaPezBussnies = categoriaPezBussnies;
        }

        // GET: api/CategoriaPez
        [HttpGet]
        public async Task<ActionResult<List<CategoriaPez>>> Get()
        {
            return await _categoriaPezBussnies.GetAllCategorias();
        }
    }
}