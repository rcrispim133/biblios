using Br.Bibliography.Data.Exceptions.Interfaces.User;

namespace Br.Bibliography.Data.Exceptions.Interfaces.UserLogin
{
    public interface IExceptionUserLoginFacade :
        IExceptionUserLoginKey,
        IExceptionUserCompose,
        IExceptionUserLogin
    { }
}
