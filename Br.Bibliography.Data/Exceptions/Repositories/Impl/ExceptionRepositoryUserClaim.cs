using Br.Bibliography.Data.Exceptions.Repositories.Base;
using Br.Bibliography.Data.Exceptions.Repositories.Interfaces;
using Br.Bibliography.Model.Entities.Impl;

namespace Br.Bibliography.Data.Exceptions.Repositories.Impl
{
    public class ExceptionRepositoryUserClaim : ExceptionRepository<EntityUserClaim>, IExceptionRepositoryUserClaim
    {
        #region CONSTRUCTOR

        protected ExceptionRepositoryUserClaim(EntityUserClaim? entity, string? message) : base(entity, message)
        {
        }

        #endregion

        #region THROW

        public static ExceptionRepositoryUserClaim CreateException(EntityUserClaim? entity, string? message) => new ExceptionRepositoryUserClaim(entity, message);

        #endregion
    }
}
