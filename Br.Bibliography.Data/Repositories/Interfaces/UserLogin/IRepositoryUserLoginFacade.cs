using Br.Bibliography.Data.Repositories.Interfaces.User;

namespace Br.Bibliography.Data.Repositories.Interfaces.UserLogin
{
    public interface IRepositoryUserLoginFacade :
        IRepositoryUserLoginKey,
        IRepositoryUserCompose,
        IRepositoryUserLogin
    { }
}