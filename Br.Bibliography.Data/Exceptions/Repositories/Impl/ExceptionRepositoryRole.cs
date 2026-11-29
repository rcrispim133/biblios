using Br.Bibliography.Data.Exceptions.Repositories.Base;
using Br.Bibliography.Data.Exceptions.Repositories.Interfaces;
using Br.Bibliography.Model.Entities.Impl;

namespace Br.Bibliography.Data.Exceptions.Repositories.Impl
{
    public class ExceptionRepositoryRole : ExceptionRepository<EntityRole>, IExceptionRepositoryRole
    {
        #region CONSTRUCTOR

        private ExceptionRepositoryRole(EntityRole? entity) : base(entity)
        {
        }

        #endregion

        #region THROW

        public static ExceptionRepositoryRole Throw() => new ExceptionRepositoryRole(null); // TODO: MESSAGE

        #endregion
    }
}
