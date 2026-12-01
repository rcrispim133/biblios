using Br.Bibliography.Data.Repositories.Interfaces.User;
using Br.Bibliography.Model.Interfaces.Role;

namespace Br.Bibliography.Data.Repositories.Interfaces.UserRole
{
    public interface IRepositoryUserRoleFacade :
        IRepositoryUserRoleKey,
        IRepositoryUserCompose,
        IRepositoryRoleCompose
    { }
}
