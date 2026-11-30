using Br.Bibliography.Data.Exceptions.Contexts.Base;
using Br.Bibliography.Data.Exceptions.Contexts.Interfaces;
using Br.Bibliography.Model.Entities.Impl;

namespace Br.Bibliography.Data.Exceptions.Contexts.Impl
{
    public class ExceptionContextCountry : ExceptionContext<EntityCountry>, IExceptionContextCountry
    {
        #region CONSTRUCTOR

        private ExceptionContextCountry(EntityCountry? entity, string? message) : base(entity, message)
        {
        }

        #endregion

        #region THROW

        public static ExceptionContextCountry CreateException(EntityCountry? entity, string? message) => new ExceptionContextCountry(entity, message); // TODO: MESSAGE

        #endregion
    }
}
