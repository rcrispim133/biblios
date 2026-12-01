using Br.Bibliography.Web.Controllers.Interfaces.UserClaim;
using Br.Bibliography.Web.Controllers.Interfaces.UserLogin;
using Br.Bibliography.Web.Controllers.Interfaces.UserRole;

namespace Br.Bibliography.Web.Controllers.Interfaces.User
{
    public interface IControllerUserFacade :
        IControllerUserKey,
        IControllerUserId,
        IControllerUser,
        IControllerUserClaimEnumerable,
        IControllerUserRoleEnumerable,
        IControllerUserLoginEnumerable
    { }
}
