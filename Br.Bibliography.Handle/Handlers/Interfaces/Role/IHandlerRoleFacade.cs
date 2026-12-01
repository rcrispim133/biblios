using Br.Bibliography.Handle.Handlers.Interfaces.UserRole;

namespace Br.Bibliography.Handle.Handlers.Interfaces.Role
{
    public interface IHandlerRoleFacade :
        IHandlerRoleKey,
        IHandlerRoleId,
        IHandlerRoleName,
        IHandlerUserRoleEnumerable
    { }
}
