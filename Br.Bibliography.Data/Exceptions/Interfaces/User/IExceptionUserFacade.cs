using Br.Bibliography.Data.Exceptions.Interfaces.UserClaim;
using Br.Bibliography.Data.Exceptions.Interfaces.UserLogin;
using Br.Bibliography.Data.Exceptions.Interfaces.UserRole;

namespace Br.Bibliography.Data.Exceptions.Interfaces.User
{
    public interface IExceptionUserFacade :
        IExceptionUserKey,
        IExceptionUserId,
        IExceptionUser,
        IExceptionUserClaimEnumerable,
        IExceptionUserRoleEnumerable,
        IExceptionUserLoginEnumerable
    { }
}
