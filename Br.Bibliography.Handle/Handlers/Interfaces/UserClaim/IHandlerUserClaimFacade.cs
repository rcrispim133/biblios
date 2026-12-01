using Br.Bibliography.Handle.Handlers.Interfaces.User;

namespace Br.Bibliography.Handle.Handlers.Interfaces.UserClaim
{
    public interface IHandlerUserClaimFacade :
        IHandlerUserClaimKey,
        IHandlerUserClaimId,
        IHandlerUserClaim,
        IHandlerUserCompose
    { }
}
