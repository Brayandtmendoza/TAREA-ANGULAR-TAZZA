using Mvc.Api.DbModel;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mvc.Bussnies
{
    public interface ICategoriaPezBussnies
    {
        Task<List<CategoriaPez>> GetAllCategorias();
        Task<CategoriaPez> GetCategoriaById(int id);
    }
}