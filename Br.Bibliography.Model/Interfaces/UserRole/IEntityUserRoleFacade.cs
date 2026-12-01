using Br.Bibliography.Model.Interfaces.Role;
using Br.Bibliography.Model.Interfaces.User;

namespace Br.Bibliography.Model.Interfaces.UserRole
{
    public interface IEntityUserRoleFacade :
        IEntityUserRoleKey,
        IEntityUserCompose,
        IEntityRoleCompose
    { }
}
