using Br.Bibliography.Data.Exceptions.Repositories.Base;
using Br.Bibliography.Data.Exceptions.Repositories.Interfaces;
using Br.Bibliography.Model.Entities.Impl;

namespace Br.Bibliography.Data.Exceptions.Repositories.Impl
{
    public class ExceptionRepositoryCountry : ExceptionRepository<EntityCountry>, IExceptionRepositoryCountry
    {
        #region CONSTRUCTOR

        private ExceptionRepositoryCountry(EntityCountry? entity) : base(entity)
        {
        }

        #endregion

        #region THROW

        public static ExceptionRepositoryCountry Throw() => new ExceptionRepositoryCountry(null); // TODO: MESSAGE

        #endregion
    }
}
