using Br.Bibliography.Handle.Handlers.Interfaces.UserClaim;
using Br.Bibliography.Handle.Handlers.Interfaces.UserLogin;
using Br.Bibliography.Handle.Handlers.Interfaces.UserRole;

namespace Br.Bibliography.Handle.Handlers.Interfaces.User
{
    public interface IHandlerUserFacade :
        IHandlerUserKey,
        IHandlerUserId,
        IHandlerUser,
        IHandlerUserClaimEnumerable,
        IHandlerUserRoleEnumerable,
        IHandlerUserLoginEnumerable
    { }
}
