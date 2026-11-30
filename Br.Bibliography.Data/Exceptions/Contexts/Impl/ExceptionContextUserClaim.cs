using Br.Bibliography.Data.Exceptions.Contexts.Base;
using Br.Bibliography.Data.Exceptions.Contexts.Interfaces;
using Br.Bibliography.Model.Entities.Impl;

namespace Br.Bibliography.Data.Exceptions.Contexts.Impl
{
    public class ExceptionContextUserClaim : ExceptionContext<EntityUserClaim>, IExceptionContextUserClaim
    {
        #region CONSTRUCTOR

        private ExceptionContextUserClaim(EntityUserClaim? entity, string? message) : base(entity, message)
        {
        }

        #endregion

        #region THROW

        public static ExceptionContextUserClaim CreateException(EntityUserClaim? entity, string? message) => new ExceptionContextUserClaim(entity, message); // TODO: MESSAGE

        #endregion
    }
}
