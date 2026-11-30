using Br.Bibliography.Data.Exceptions.Repositories.Base;
using Br.Bibliography.Data.Exceptions.Repositories.Interfaces;
using Br.Bibliography.Model.Entities.Impl;

namespace Br.Bibliography.Data.Exceptions.Repositories.Impl
{
    public class ExceptionRepositoryUserLogin : ExceptionRepository<EntityUserLogin>, IExceptionRepositoryUserLogin
    {
        #region CONSTRUCTOR

        protected ExceptionRepositoryUserLogin(EntityUserLogin? entity, string? message) : base(entity, message)
        {
        }

        #endregion

        #region THROW

        public static ExceptionRepositoryUserLogin CreateException(EntityUserLogin? entity, string? message) => new ExceptionRepositoryUserLogin(entity, message);

        #endregion
    }
}
