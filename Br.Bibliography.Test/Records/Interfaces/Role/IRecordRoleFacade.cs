using Br.Bibliography.Test.Records.Interfaces.UserRole;

namespace Br.Bibliography.Test.Records.Interfaces.Role
{
    public interface IRecordRoleFacade :
        IRecordRoleKey,
        IRecordRoleId,
        IRecordRoleName,
        IRecordUserRoleEnumerable
    { }
}
