using Br.Bibliography.Data.Contexts.Interfaces;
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

        #region FACTORY

        public static IRepositoryUser CreateRepository(IContextUser context) => new RepositoryUser(context);

        #endregion
    }
}
