using Br.Bibliography.Data.Contexts.Interfaces;
using Br.Bibliography.Data.Exceptions.Base;
using Br.Bibliography.Data.Exceptions.Repositories.Impl;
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

        #region EXCEPTION

        public override Exception<EntityUserClaim> Exception<TRepository>(EntityUserClaim? entity, string? message) => ExceptionRepositoryUserClaim.CreateException(entity, message);

        #endregion

        #region FACTORY

        public static IRepositoryUserClaim CreateRepository(IContextUserClaim context) => new RepositoryUserClaim(context);

        #endregion
    }
}
