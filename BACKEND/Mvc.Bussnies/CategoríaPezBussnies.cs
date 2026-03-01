using Mvc.Api.DbModel;
using Mvc.Repository;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mvc.Bussnies
{
    public class CategoriaPezBussnies : ICategoriaPezBussnies
    {
        private readonly ICategoriaPezRepository _categoriaPezRepository;

        public CategoriaPezBussnies(ICategoriaPezRepository categoriaPezRepository)
        {
            _categoriaPezRepository = categoriaPezRepository;
        }

        public async Task<List<CategoriaPez>> GetAllCategorias()
        {
            return await _categoriaPezRepository.GetAllCategorias();
        }
    }
}