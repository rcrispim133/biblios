using Br.Bibliography.Test.Units.Interfaces.UserClaim;
using Br.Bibliography.Test.Units.Interfaces.UserLogin;
using Br.Bibliography.Test.Units.Interfaces.UserRole;

namespace Br.Bibliography.Test.Units.Interfaces.User
{
    public interface IUnitUserFacade :
        IUnitUserKey,
        IUnitUserId,
        IUnitUser,
        IUnitUserClaimEnumerable,
        IUnitUserRoleEnumerable,
        IUnitUserLoginEnumerable
    { }
}
