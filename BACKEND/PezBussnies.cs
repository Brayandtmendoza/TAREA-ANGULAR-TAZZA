using Mvc.Api.DbModel;
using Mvc.Repository;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mvc.Bussnies
{
    public class PezBussnies : IPezBussnies
    {
        private readonly IPezRepository _pezRepository;

        public PezBussnies(IPezRepository pezRepository)
        {
            _pezRepository = pezRepository;
        }

        public async Task<List<Pez>> GetAllPeces() => await _pezRepository.GetAllPeces();

        public async Task<Pez> GetPezById(int id) => await _pezRepository.GetPezById(id);

        public async Task<int> InsertPez(Pez pez)
        {
            // Ejemplo de validación de negocio
            if (pez.EdadMeses < 0) return 0;
            return await _pezRepository.InsertPez(pez);
        }

        public async Task<bool> UpdatePez(Pez pez) => await _pezRepository.UpdatePez(pez);

        public async Task<bool> DeletePez(int id) => await _pezRepository.DeletePez(id);
    }
}