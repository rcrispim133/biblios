using Br.Bibliography.Data.Repositories.Interfaces.UserClaim;
using Br.Bibliography.Data.Repositories.Interfaces.UserLogin;
using Br.Bibliography.Data.Repositories.Interfaces.UserRole;

namespace Br.Bibliography.Data.Repositories.Interfaces.User
{
    public interface IRepositoryUserFacade :
        IRepositoryUserKey,
        IRepositoryUserId,
        IRepositoryUser,
        IRepositoryUserClaimEnumerable,
        IRepositoryUserRoleEnumerable,
        IRepositoryUserLoginEnumerable
    { }
}