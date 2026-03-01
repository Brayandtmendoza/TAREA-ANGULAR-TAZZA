using DbModel.demoDb;
using Microsoft.EntityFrameworkCore;
using Mvc.Api.DbModel;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mvc.Repository
{
    public class PezRepository : IPezRepository
    {
        private readonly _demoContext _context;

        public PezRepository(_demoContext context)
        {
            _context = context;
        }

        public async Task<List<Pez>> GetAllPeces()
        {
            // .Include permite traer los datos de la categoría asociada (como el nombre de la categoría)
            return await _context.Pez.Include(p => p.Categoria).ToListAsync();
        }

        public async Task<Pez> GetPezById(int id)
        {
            return await _context.Pez.Include(p => p.Categoria)
                                     .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<int> InsertPez(Pez pez)
        {
            pez.DateCreated = DateTime.Now;
            _context.Pez.Add(pez);
            await _context.SaveChangesAsync();
            return pez.Id;
        }

        public async Task<bool> UpdatePez(Pez pez)
        {
            var existente = await _context.Pez.FirstOrDefaultAsync(p => p.Id == pez.Id);
            if (existente == null) return false;

            // Mapeo según columnas de tu SQL
            existente.IdCategoria = pez.IdCategoria;
            existente.Especie = pez.Especie;
            existente.NombreComun = pez.NombreComun;
            existente.Color = pez.Color;
            existente.EdadMeses = pez.EdadMeses;
            existente.PeceraAsignada = pez.PeceraAsignada;

            existente.UserUpdate = pez.UserUpdate;
            existente.DateUpdate = DateTime.Now;

            _context.Pez.Update(existente);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeletePez(int id)
        {
            var pez = await _context.Pez.FirstOrDefaultAsync(p => p.Id == id);
            if (pez == null) return false;

            _context.Pez.Remove(pez);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}