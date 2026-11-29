using Br.Bibliography.Data.Exceptions.Repositories.Base;
using Br.Bibliography.Data.Exceptions.Repositories.Interfaces;
using Br.Bibliography.Model.Entities.Impl;

namespace Br.Bibliography.Data.Exceptions.Repositories.Impl
{
    public class ExceptionRepositoryUser : ExceptionRepository<EntityUser>, IExceptionRepositoryUser
    {
        #region CONSTRUCTOR

        private ExceptionRepositoryUser(EntityUser? entity) : base(entity)
        {
        }

        #endregion

        #region THROW

        public static ExceptionRepositoryUser Throw() => new ExceptionRepositoryUser(null); // TODO: static abstract

        #endregion
    }
}
