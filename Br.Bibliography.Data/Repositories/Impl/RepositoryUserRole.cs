using Br.Bibliography.Data.Contexts.Interfaces;
using Br.Bibliography.Data.Exceptions.Base;
using Br.Bibliography.Data.Exceptions.Repositories.Impl;
using Br.Bibliography.Data.Repositories.Base;
using Br.Bibliography.Data.Repositories.Interfaces;
using Br.Bibliography.Model.Entities.Impl;

namespace Br.Bibliography.Data.Repositories.Impl
{
    public class RepositoryUserRole : Repository<EntityUserRole>, IRepositoryUserRole
    {
        #region CONSTRUCTOR

        private RepositoryUserRole(IContextUserRole context) : base(context)
        {
            Context = context;
        }

        #endregion

        #region EXCEPTION

        public override Exception<EntityUserRole> Exception<TRepository>(EntityUserRole? entity, string? message) => ExceptionRepositoryUserRole.CreateException(entity, message);

        #endregion

        #region FACTORY

        public static IRepositoryUserRole CreateRepository(IContextUserRole context) => new RepositoryUserRole(context);

        #endregion
    }
}
