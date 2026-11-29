using Br.Bibliography.Data.Exceptions.Repositories.Base;
using Br.Bibliography.Data.Exceptions.Repositories.Interfaces;
using Br.Bibliography.Model.Entities.Impl;

namespace Br.Bibliography.Data.Exceptions.Repositories.Impl
{
    public class ExceptionRepositoryUserRole : ExceptionRepository<EntityUserRole>, IExceptionRepositoryUserRole
    {
        #region CONSTRUCTOR

        private ExceptionRepositoryUserRole(EntityUserRole? entity, string? message) : base(entity, message)
        {
        }

        #endregion

        #region THROW

        public static ExceptionRepositoryUserRole CreateException(EntityUserRole? entity, string? message) => new ExceptionRepositoryUserRole(entity, message);

        #endregion
    }
}
