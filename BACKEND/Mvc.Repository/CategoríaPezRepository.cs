using DbModel.demoDb;
using Microsoft.EntityFrameworkCore;
using Mvc.Api.DbModel;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mvc.Repository
{
    public class CategoriaPezRepository : ICategoriaPezRepository
    {
        private readonly _demoContext _context;

        public CategoriaPezRepository(_demoContext context)
        {
            _context = context;
        }

        public async Task<List<CategoriaPez>> GetAllCategorias()
        {
            return await _context.CategoriaPez.ToListAsync();
        }

        public async Task<CategoriaPez> GetCategoriaById(int id)
        {
            return await _context.CategoriaPez.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<int> InsertCategoria(CategoriaPez categoria)
        {
            categoria.DateCreated = DateTime.Now;
            _context.CategoriaPez.Add(categoria);
            await _context.SaveChangesAsync();
            return categoria.Id;
        }

        public async Task<bool> UpdateCategoria(CategoriaPez categoria)
        {
            var existente = await _context.CategoriaPez.FirstOrDefaultAsync(c => c.Id == categoria.Id);
            if (existente == null) return false;

            existente.Codigo = categoria.Codigo;
            existente.NombreCategoria = categoria.NombreCategoria;
            existente.UserUpdate = categoria.UserUpdate;
            existente.DateUpdate = DateTime.Now;

            _context.CategoriaPez.Update(existente);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteCategoria(int id)
        {
            var categoria = await _context.CategoriaPez.FirstOrDefaultAsync(c => c.Id == id);
            if (categoria == null) return false;

            _context.CategoriaPez.Remove(categoria);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}