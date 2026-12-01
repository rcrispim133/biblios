using Br.Bibliography.Data.Exceptions.Interfaces.Role;
using Br.Bibliography.Data.Exceptions.Interfaces.User;

namespace Br.Bibliography.Data.Exceptions.Interfaces.UserRole
{
    public interface IExceptionUserRoleFacade :
        IExceptionUserRoleKey,
        IExceptionUserCompose,
        IExceptionRoleCompose
    { }
}
