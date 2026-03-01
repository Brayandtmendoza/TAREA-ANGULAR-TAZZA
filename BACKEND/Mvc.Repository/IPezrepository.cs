using Mvc.Api.DbModel;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mvc.Repository
{
    public interface IPezRepository
    {
        Task<List<Pez>> GetAllPeces();
        Task<Pez> GetPezById(int id);
        Task<int> InsertPez(Pez pez);
        Task<bool> UpdatePez(Pez pez);
        Task<bool> DeletePez(int id);
    }
}