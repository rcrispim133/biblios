using Br.Bibliography.Data.Contexts.Interfaces;
using Br.Bibliography.Data.Repositories.Base;
using Br.Bibliography.Data.Repositories.Interfaces;
using Br.Bibliography.Model.Entities.Impl;

namespace Br.Bibliography.Data.Repositories.Impl
{
    public class RepositoryUserClaim : Repository<EntityUserClaim>, IRepositoryUserClaim
    {
        #region CONSTRUCTOR

        private RepositoryUserClaim(IContextUserClaim context) : base(context) { }

        #endregion

        #region FACTORY

        public static IRepositoryUserClaim CreateRepository(IContextUserClaim context) => new RepositoryUserClaim(context);

        #endregion
    }
}
