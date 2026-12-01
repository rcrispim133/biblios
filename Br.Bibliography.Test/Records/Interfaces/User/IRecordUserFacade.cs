using Br.Bibliography.Test.Records.Interfaces.UserClaim;
using Br.Bibliography.Test.Records.Interfaces.UserLogin;
using Br.Bibliography.Test.Records.Interfaces.UserRole;

namespace Br.Bibliography.Test.Records.Interfaces.User
{
    public interface IRecordUserFacade :
        IRecordUserKey,
        IRecordUserId,
        IRecordUser,
        IRecordUserClaimEnumerable,
        IRecordUserRoleEnumerable,
        IRecordUserLoginEnumerable
    { }
}
