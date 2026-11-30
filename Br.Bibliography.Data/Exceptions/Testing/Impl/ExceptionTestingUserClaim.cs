using Br.Bibliography.Data.Exceptions.Testing.Base;
using Br.Bibliography.Data.Exceptions.Testing.Interfaces;
using Br.Bibliography.Model.Entities.Impl;

namespace Br.Bibliography.Data.Exceptions.Testing.Impl
{
    public class ExceptionTestingUserClaim : ExceptionTesting<EntityUserClaim>, IExceptionTestingUserClaim
    {
        #region CONSTRUCTOR

        protected ExceptionTestingUserClaim(EntityUserClaim? entity, string? message) : base(entity, message)
        {
        }

        #endregion

        #region THROW

        public static ExceptionTestingUserClaim CreateException(EntityUserClaim? entity, string? message) => new ExceptionTestingUserClaim(entity, message);

        #endregion
    }
}
