using Br.Bibliography.Data.Repositories.Interfaces.UserRole;

namespace Br.Bibliography.Data.Repositories.Interfaces.Role
{
    public interface IRepositoryRoleFacade :
        IRepositoryRoleKey,
        IRepositoryRoleId,
        IRepositoryRoleName,
        IRepositoryUserRoleEnumerable
    { }
}
