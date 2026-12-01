using Br.Bibliography.Web.Controllers.Interfaces.User;

namespace Br.Bibliography.Web.Controllers.Interfaces.UserClaim
{
    public interface IControllerUserClaimFacade :
        IControllerUserClaimKey,
        IControllerUserClaimId,
        IControllerUserClaim,
        IControllerUserCompose
    { }
}
