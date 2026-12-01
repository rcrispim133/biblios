using Br.Bibliography.Handle.Handlers.Interfaces.User;

namespace Br.Bibliography.Handle.Handlers.Interfaces.UserLogin
{
    public interface IHandlerUserLoginFacade :
        IHandlerUserLoginKey,
        IHandlerUserCompose,
        IHandlerUserLogin
    { }
}
