using Br.Bibliography.Data.Contexts.Interfaces;
using Br.Bibliography.Data.Exceptions.Base;
using Br.Bibliography.Data.Exceptions.Repositories.Impl;
using Br.Bibliography.Data.Repositories.Base;
using Br.Bibliography.Data.Repositories.Interfaces;
using Br.Bibliography.Model.Entities.Impl;

namespace Br.Bibliography.Data.Repositories.Impl
{
    public class RepositoryRole : Repository<EntityRole>, IRepositoryRole
    {
        #region CONSTRUCTOR

        private RepositoryRole(IContextRole context) : base(context) { }

        #endregion

        #region EXCEPTION

        public override Exception<EntityRole> Exception<TRepository>(EntityRole? entity, string? message) => ExceptionRepositoryRole.CreateException(entity, message);

        #endregion

        #region FACTORY

        public static IRepositoryRole CreateRepository(IContextRole context) => new RepositoryRole(context);

        #endregion
    }
}
