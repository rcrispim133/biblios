using Br.Bibliography.Model.Interfaces.UserRole;

namespace Br.Bibliography.Model.Interfaces.Role
{
    public interface IEntityRoleFacade :
        IEntityRoleKey,
        IEntityRoleId,
        IEntityRoleName,
        IEntityUserRoleEnumerable
    { }
}
