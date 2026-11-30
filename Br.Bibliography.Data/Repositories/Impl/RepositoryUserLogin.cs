using Br.Bibliography.Data.Contexts.Interfaces;
using Br.Bibliography.Data.Exceptions.Base;
using Br.Bibliography.Data.Exceptions.Repositories.Impl;
using Br.Bibliography.Data.Repositories.Base;
using Br.Bibliography.Data.Repositories.Interfaces;
using Br.Bibliography.Model.Entities.Impl;

namespace Br.Bibliography.Data.Repositories.Impl
{
    public class RepositoryUserLogin : Repository<EntityUserLogin>, IRepositoryUserLogin
    {
        #region CONSTRUCTOR

        private RepositoryUserLogin(IContextUserLogin context) : base(context) { }

        #endregion

        #region EXCEPTION

        public override Exception<EntityUserLogin> Exception<TRepository>(EntityUserLogin? entity, string? message) => ExceptionRepositoryUserLogin.CreateException(entity, message);

        #endregion

        #region FACTORY

        public static IRepositoryUserLogin CreateRepository(IContextUserLogin context) => new RepositoryUserLogin(context);

        #endregion
    }
}
