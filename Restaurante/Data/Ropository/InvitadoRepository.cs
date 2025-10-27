using Microsoft.EntityFrameworkCore;
using Restaurante.Data.Ropository.IRepository;
using Restaurante.Models.Tables;
using System.Linq;
using System.Linq.Expressions;

namespace Restaurante.Data.Ropository
{
    public class InvitadoRepository : IInvitadoRepository
    {
        private readonly RestauranteContext _context;

        public InvitadoRepository(RestauranteContext context)
        {
            _context = context;
        }

        // Agregar un nuevo invitado
        public async Task<bool> AddInvitado(Invitado model)
        {
            await _context.Invitados.AddAsync(model);
            return await Save();
        }

        // Obtener todos los invitados, con o sin filtro lambda
        public async Task<List<Invitado>> GetAllInvitadosLambda(Expression<Func<Invitado, bool>>? predicate = null)
        {
            IQueryable<Invitado> query = _context.Invitados
                .Include(i => i.AcompanantedeNavigation)
                .Include(i => i.InverseAcompanantedeNavigation);

            if (predicate != null)
                query = query.Where(predicate);

            return await query.ToListAsync();
        }

        // Obtener un invitado específico por condición
        public async Task<Invitado?> GetByCondition(Expression<Func<Invitado, bool>> predicate)
        {
            return await _context.Invitados
                .Include(i => i.AcompanantedeNavigation)
                .Include(i => i.InverseAcompanantedeNavigation)
                .FirstOrDefaultAsync(predicate);
        }

        // Actualizar un invitado existente
        public async Task<bool> UpdateInvitado(Invitado model)
        {
            _context.Invitados.Update(model);
            return await Save();
        }

        // Eliminar un invitado
        public async Task<bool> RemoveInvitado(Invitado model)
        {
            _context.Invitados.Remove(model);
            return await Save();
        }

        // Guardar cambios en la base de datos
        public async Task<bool> Save()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
