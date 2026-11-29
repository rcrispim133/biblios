using Br.Bibliography.Data.Exceptions.Repositories.Base;
using Br.Bibliography.Data.Exceptions.Repositories.Interfaces;
using Br.Bibliography.Model.Entities.Impl;

namespace Br.Bibliography.Data.Exceptions.Repositories.Impl
{
    public class ExceptionRepositoryUser : ExceptionRepository<EntityUser>, IExceptionRepositoryUser
    {
        #region CONSTRUCTOR

        private ExceptionRepositoryUser(EntityUser? entity, string? message) : base(entity, message)
        {
        }

        #endregion

        #region THROW

        public static ExceptionRepositoryUser CreateException(EntityUser? entity, string? message) => new ExceptionRepositoryUser(entity, message); // TODO: MESSAGE

        #endregion
    }
}
