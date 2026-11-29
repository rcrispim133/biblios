using Br.Bibliography.Data.Exceptions.Testing.Base;
using Br.Bibliography.Data.Exceptions.Testing.Interfaces;
using Br.Bibliography.Model.Entities.Impl;

namespace Br.Bibliography.Data.Exceptions.Testing.Impl
{
    public class ExceptionTestingCountry : ExceptionTesting<EntityCountry>, IExceptionTestingCountry
    {
        #region CONSTRUCTOR

        protected ExceptionTestingCountry(EntityCountry? entity) : base(entity)
        {
        }

        #endregion

        #region THROW

        // TODO: static abstract

        public static ExceptionTestingCountry Throw() => new ExceptionTestingCountry(null);

        #endregion
    }
}
