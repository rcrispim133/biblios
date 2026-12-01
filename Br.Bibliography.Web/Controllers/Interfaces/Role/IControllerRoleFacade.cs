using Br.Bibliography.Web.Controllers.Interfaces.UserRole;

namespace Br.Bibliography.Web.Controllers.Interfaces.Role
{
    public interface IControllerRoleFacade :
        IControllerRoleKey,
        IControllerRoleId,
        IControllerRoleName,
        IControllerUserRoleEnumerable
    { }
}
