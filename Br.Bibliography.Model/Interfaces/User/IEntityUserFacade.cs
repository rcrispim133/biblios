using Br.Bibliography.Model.Interfaces.UserClaim;
using Br.Bibliography.Model.Interfaces.UserLogin;
using Br.Bibliography.Model.Interfaces.UserRole;

namespace Br.Bibliography.Model.Interfaces.User
{
    public interface IEntityUserFacade :
        IEntityUserKey,
        IEntityUserId,
        IEntityUser,
        IEntityUserClaimEnumerable,
        IEntityUserRoleEnumerable,
        IEntityUserLoginEnumerable
    { }
}
