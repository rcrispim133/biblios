using Br.Bibliography.Test.Records.Interfaces.Role;
using Br.Bibliography.Test.Records.Interfaces.User;

namespace Br.Bibliography.Test.Records.Interfaces.UserRole
{
    public interface IRecordUserRoleFacade :
        IRecordUserRoleKey,
        IRecordUserCompose,
        IRecordRoleCompose
    { }
}
