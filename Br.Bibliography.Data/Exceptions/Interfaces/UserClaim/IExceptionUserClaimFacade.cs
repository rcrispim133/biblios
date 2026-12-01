using Br.Bibliography.Data.Exceptions.Interfaces.User;

namespace Br.Bibliography.Data.Exceptions.Interfaces.UserClaim
{
    public interface IExceptionUserClaimFacade :
        IExceptionUserClaimKey,
        IExceptionUserClaimId,
        IExceptionUserClaim,
        IExceptionUserCompose
    { }
}
