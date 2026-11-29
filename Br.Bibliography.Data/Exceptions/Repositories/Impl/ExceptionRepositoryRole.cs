using Br.Bibliography.Data.Exceptions.Repositories.Base;
using Br.Bibliography.Data.Exceptions.Repositories.Interfaces;
using Br.Bibliography.Model.Entities.Impl;

namespace Br.Bibliography.Data.Exceptions.Repositories.Impl
{
    public class ExceptionRepositoryRole : ExceptionRepository<EntityRole>, IExceptionRepositoryRole
    {
        #region CONSTRUCTOR

        private ExceptionRepositoryRole(EntityRole? entity, string? message) : base(entity, message)
        {
        }

        #endregion

        #region THROW

        public static ExceptionRepositoryRole CreateException(EntityRole? entity, string? message) => new ExceptionRepositoryRole(entity, message); // TODO: MESSAGE

        #endregion
    }
}
