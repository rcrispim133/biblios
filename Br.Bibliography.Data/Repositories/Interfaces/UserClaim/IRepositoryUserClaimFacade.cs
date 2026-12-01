using Br.Bibliography.Data.Repositories.Interfaces.User;

namespace Br.Bibliography.Data.Repositories.Interfaces.UserClaim
{
    public interface IRepositoryUserClaimFacade :
        IRepositoryUserClaimKey,
        IRepositoryUserClaimId,
        IRepositoryUserClaim,
        IRepositoryUserCompose
    { }
}