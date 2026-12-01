using Br.Bibliography.Data.Exceptions.Interfaces.UserRole;

namespace Br.Bibliography.Data.Exceptions.Interfaces.Role
{
    public interface IExceptionRoleFacade :
        IExceptionRoleKey,
        IExceptionRoleId,
        IExceptionRoleName,
        IExceptionUserRoleEnumerable
    { }
}
