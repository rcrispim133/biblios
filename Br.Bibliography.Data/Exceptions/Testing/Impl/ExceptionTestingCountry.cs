using Br.Bibliography.Data.Exceptions.Testing.Base;
using Br.Bibliography.Data.Exceptions.Testing.Interfaces;
using Br.Bibliography.Model.Entities.Impl;

namespace Br.Bibliography.Data.Exceptions.Testing.Impl
{
    public class ExceptionTestingCountry : ExceptionTesting<EntityCountry>, IExceptionTestingCountry
    {
        #region CONSTRUCTOR

        protected ExceptionTestingCountry(EntityCountry? entity, string? message) : base(entity, message)
        {
        }

        #endregion

        #region THROW

        public static ExceptionTestingCountry CreateException(EntityCountry? entity, string? message) => new ExceptionTestingCountry(entity, message);

        #endregion
    }
}
