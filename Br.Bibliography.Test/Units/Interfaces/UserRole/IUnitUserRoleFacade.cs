using Br.Bibliography.Test.Units.Interfaces.Role;
using Br.Bibliography.Test.Units.Interfaces.User;

namespace Br.Bibliography.Test.Units.Interfaces.UserRole
{
    public interface IUnitUserRoleFacade :
        IUnitUserRoleKey,
        IUnitUserCompose,
        IUnitRoleCompose
    { }
}
