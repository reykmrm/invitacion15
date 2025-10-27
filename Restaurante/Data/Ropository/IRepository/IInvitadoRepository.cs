using Restaurante.Models.Tables;
using System.Linq.Expressions;

namespace Restaurante.Data.Ropository.IRepository
{
    public interface IInvitadoRepository
    {
        Task<bool> AddInvitado(Invitado model);
        Task<List<Invitado>> GetAllInvitadosLambda(Expression<Func<Invitado, bool>>? predicate = null);
        Task<Invitado?> GetByCondition(Expression<Func<Invitado, bool>> predicate);
        Task<bool> UpdateInvitado(Invitado model);
        Task<bool> RemoveInvitado(Invitado model);
        Task<bool> Save();
    }
}
