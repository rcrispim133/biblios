using Br.Bibliography.Web.Controllers.Interfaces.User;

namespace Br.Bibliography.Web.Controllers.Interfaces.UserLogin
{
    public interface IControllerUserLoginFacade :
        IControllerUserLoginKey,
        IControllerUserCompose,
        IControllerUserLogin
    { }
}
