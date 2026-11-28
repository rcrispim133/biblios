using Br.Bibliography.Data.Contexts.Interfaces;
using Br.Bibliography.Data.Repositories.Base.Impl;
using Br.Bibliography.Data.Repositories.Interfaces.Identity;
using Br.Bibliography.Model.Entities.Impl.Identity;

namespace Br.Bibliography.Data.Repositories.Impl.Identity
{
    public class RepositoryRole : RepositoryBase<EntityRole>, IRepositoryRole
    {
        #region Constructor

        private RepositoryRole(IContextRole context) : base(context) { }

        #endregion

        #region Factory

        public static IRepositoryRole Factory(IContextRole context) => new RepositoryRole(context);

        #endregion
    }
}
