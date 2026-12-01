using Br.Bibliography.Handle.Handlers.Interfaces.User;

namespace Br.Bibliography.Handle.Handlers.Interfaces.UserRole
{
    public interface IHandlerUserRoleFacade :
        IHandlerUserRoleKey,
        IHandlerUserCompose,
        IHandlerRoleCompose
    { }
}
