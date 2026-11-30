using Br.Bibliography.Data.Contexts.Interfaces;
using Br.Bibliography.Data.Exceptions.Base;
using Br.Bibliography.Data.Exceptions.Repositories.Impl;
using Br.Bibliography.Data.Repositories.Base;
using Br.Bibliography.Data.Repositories.Interfaces;
using Br.Bibliography.Model.Entities.Impl;

namespace Br.Bibliography.Data.Repositories.Impl
{
    public class RepositoryUser : Repository<EntityUser>, IRepositoryUser
    {
        #region CONSTRUCTOR

        private RepositoryUser(IContextUser context) : base(context) { }

        #endregion

        #region EXCEPTION

        public override Exception<EntityUser> Exception<TRepository>(EntityUser? entity, string? message) => ExceptionRepositoryUser.CreateException(entity, message);

        #endregion

        #region FACTORY

        public static IRepositoryUser CreateRepository(IContextUser context) => new RepositoryUser(context);

        #endregion
    }
}
