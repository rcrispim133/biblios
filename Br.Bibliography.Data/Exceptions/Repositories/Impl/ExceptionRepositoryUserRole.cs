using Br.Bibliography.Data.Exceptions.Repositories.Base;
using Br.Bibliography.Data.Exceptions.Repositories.Interfaces;
using Br.Bibliography.Model.Entities.Impl;

namespace Br.Bibliography.Data.Exceptions.Repositories.Impl
{
    public class ExceptionRepositoryUserRole : ExceptionRepository<EntityUserRole>, IExceptionRepositoryUserRole
    {
        #region CONSTRUCTOR

        private ExceptionRepositoryUserRole(EntityUserRole? entity) : base(entity)
        {
        }

        #endregion

        #region THROW

        public static ExceptionRepositoryUserRole Throw() => new ExceptionRepositoryUserRole(null);

        #endregion
    }
}
