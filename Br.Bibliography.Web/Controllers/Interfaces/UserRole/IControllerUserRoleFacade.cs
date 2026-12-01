using Br.Bibliography.Web.Controllers.Interfaces.User;

namespace Br.Bibliography.Web.Controllers.Interfaces.UserRole
{
    public interface IControllerUserRoleFacade :
        IControllerUserRoleKey,
        IControllerUserCompose,
        IControllerRoleCompose
    { }
}
