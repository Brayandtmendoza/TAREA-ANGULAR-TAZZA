using Mvc.Api.DbModel;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mvc.Repository
{
    public interface ICategoriaPezRepository
    {
        Task<List<CategoriaPez>> GetAllCategorias();
        Task<CategoriaPez> GetCategoriaById(int id);
        Task<int> InsertCategoria(CategoriaPez categoria);
        Task<bool> UpdateCategoria(CategoriaPez categoria);
        Task<bool> DeleteCategoria(int id);
    }
}