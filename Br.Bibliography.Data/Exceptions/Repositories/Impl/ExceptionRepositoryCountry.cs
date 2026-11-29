using Br.Bibliography.Data.Exceptions.Repositories.Base;
using Br.Bibliography.Data.Exceptions.Repositories.Interfaces;
using Br.Bibliography.Model.Entities.Impl;

namespace Br.Bibliography.Data.Exceptions.Repositories.Impl
{
    public class ExceptionRepositoryCountry : ExceptionRepository<EntityCountry>, IExceptionRepositoryCountry
    {
        #region CONSTRUCTOR

        private ExceptionRepositoryCountry(EntityCountry? entity, string? message) : base(entity, message)
        {
        }

        #endregion

        #region THROW

        public static ExceptionRepositoryCountry CreateException(EntityCountry? entity, string? message) => new ExceptionRepositoryCountry(entity, message); // TODO: MESSAGE

        #endregion
    }
}
