using Br.Bibliography.Model.Interfaces.User;

namespace Br.Bibliography.Model.Interfaces.UserClaim
{
    public interface IEntityUserClaimFacade :
        IEntityUserClaimKey,
        IEntityUserClaimId,
        IEntityUserClaim,
        IEntityUserCompose
    { }
}
