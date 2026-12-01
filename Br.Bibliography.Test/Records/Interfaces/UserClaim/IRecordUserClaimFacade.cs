using Br.Bibliography.Test.Records.Interfaces.User;

namespace Br.Bibliography.Test.Records.Interfaces.UserClaim
{
    public interface IRecordUserClaimFacade :
        IRecordUserClaimKey,
        IRecordUserClaimId,
        IRecordUserClaim,
        IRecordUserCompose
    { }
}
